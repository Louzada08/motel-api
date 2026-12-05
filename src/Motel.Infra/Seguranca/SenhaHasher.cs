using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Motel.Application.Autenticacao;

namespace Motel.Infra.Seguranca;

/// <summary>
/// Confere senhas nos dois formatos: PBKDF2-SHA256 (atual, prefixo "PBKDF2$") e o formato do sistema legado.
/// </summary>
public sealed class SenhaHasher(IOptions<SegurancaOptions> opcoes) : ISenhaHasher
{
    private const string Prefixo = "PBKDF2";
    private const int TamanhoSalt = 16;
    private const int TamanhoHash = 32;

    public ResultadoVerificacaoSenha Verificar(string senha, string hashArmazenado)
    {
        ArgumentNullException.ThrowIfNull(senha);
        if (string.IsNullOrEmpty(hashArmazenado))
            return ResultadoVerificacaoSenha.Invalida;

        if (hashArmazenado.StartsWith(Prefixo + "$", StringComparison.Ordinal))
            return VerificarPbkdf2(senha, hashArmazenado);

        var legado = Encoding.UTF8.GetBytes(SenhaLegada.Criptografar(senha));
        var armazenado = Encoding.UTF8.GetBytes(hashArmazenado);
        return CryptographicOperations.FixedTimeEquals(legado, armazenado)
            ? ResultadoVerificacaoSenha.ValidaPrecisaAtualizar
            : ResultadoVerificacaoSenha.Invalida;
    }

    public string? GerarHashAtualizado(string senha)
        => opcoes.Value.MigrarSenhasLegadas ? GerarPbkdf2(senha) : null;

    private string GerarPbkdf2(string senha)
    {
        var iteracoes = opcoes.Value.IteracoesPbkdf2;
        var salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, TamanhoHash);
        return string.Join('$', Prefixo, iteracoes.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt), Convert.ToBase64String(hash));
    }

    private ResultadoVerificacaoSenha VerificarPbkdf2(string senha, string armazenado)
    {
        var partes = armazenado.Split('$');
        if (partes.Length != 4 || !int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out var iteracoes))
            return ResultadoVerificacaoSenha.Invalida;

        byte[] salt, esperado;
        try
        {
            salt = Convert.FromBase64String(partes[2]);
            esperado = Convert.FromBase64String(partes[3]);
        }
        catch (FormatException)
        {
            return ResultadoVerificacaoSenha.Invalida;
        }

        var calculado = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, esperado.Length);
        if (!CryptographicOperations.FixedTimeEquals(calculado, esperado))
            return ResultadoVerificacaoSenha.Invalida;

        return iteracoes < opcoes.Value.IteracoesPbkdf2
            ? ResultadoVerificacaoSenha.ValidaPrecisaAtualizar
            : ResultadoVerificacaoSenha.Valida;
    }
}
