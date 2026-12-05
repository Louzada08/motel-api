using System.ComponentModel.DataAnnotations;
using Motel.Core.Entities;

namespace Motel.Application.Autenticacao;

public sealed record LoginRequest(
    [Required, MaxLength(40)] string Login,
    [Required, MaxLength(100)] string Senha);

public sealed record TokenResponse(string AccessToken, DateTime ExpiraEmUtc, string Nome, IReadOnlyList<string> Perfis);

public enum ResultadoVerificacaoSenha
{
    Invalida,
    Valida,
    /// <summary>Senha correta, mas gravada em formato antigo; deve ser regravada.</summary>
    ValidaPrecisaAtualizar
}

public interface ISenhaHasher
{
    ResultadoVerificacaoSenha Verificar(string senha, string hashArmazenado);
    /// <summary>Gera o hash no formato atual, ou null se a migração de senhas não estiver habilitada.</summary>
    string? GerarHashAtualizado(string senha);
}

public interface IGeradorToken
{
    TokenResponse Gerar(Usuario usuario, IReadOnlyList<string> perfis);
}

public sealed class CredenciaisInvalidasException() : Exception("Usuário ou senha inválidos.");
