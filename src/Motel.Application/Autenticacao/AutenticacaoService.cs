using Microsoft.Extensions.Logging;
using Motel.Application.Common;
using Motel.Core.Entities;
using Motel.Core.Interfaces;

namespace Motel.Application.Autenticacao;

public sealed partial class AutenticacaoService(
    IUsuarioRepository usuarios,
    ISenhaHasher senhaHasher,
    IGeradorToken geradorToken,
    IUnitOfWork unitOfWork,
    ILogger<AutenticacaoService> logger) : IAutenticacaoService
{
    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var usuario = await usuarios.ObterPorLoginAsync(request.Login.Trim(), cancellationToken)
            ?? throw new CredenciaisInvalidasException();

        var resultado = senhaHasher.Verificar(request.Senha, usuario.SenhaHash);
        if (resultado == ResultadoVerificacaoSenha.Invalida)
            throw new CredenciaisInvalidasException();

        if (resultado == ResultadoVerificacaoSenha.ValidaPrecisaAtualizar)
            await AtualizarHashAsync(usuario, request.Senha, cancellationToken);

        return geradorToken.Gerar(usuario, ObterPerfis(usuario));
    }

    /// <summary>
    /// Regrava a senha no formato atual. Se falhar (ex.: coluna ainda com 40 caracteres), registra
    /// o erro e deixa o login seguir, porque a senha já foi conferida. A migração é tentada de novo no próximo login.
    /// </summary>
    private async Task AtualizarHashAsync(Usuario usuario, string senha, CancellationToken cancellationToken)
    {
        if (senhaHasher.GerarHashAtualizado(senha) is not { } novoHash)
            return;

        var hashAnterior = usuario.SenhaHash;
        try
        {
            usuario.AlterarSenhaHash(novoHash);
            await unitOfWork.SalvarAsync(cancellationToken);
            LogSenhaMigrada(logger, usuario.Id);
        }
#pragma warning disable CA1031 // falha na migração não pode impedir um login com senha correta
        catch (Exception ex) when (ex is not OperationCanceledException)
#pragma warning restore CA1031
        {
            usuario.AlterarSenhaHash(hashAnterior);
            LogFalhaMigracao(logger, ex, usuario.Id);
        }
    }

    private static List<string> ObterPerfis(Usuario usuario)
    {
        var perfis = new List<string>();
        if (usuario.Grupo?.Administrador == true) perfis.Add(Perfis.Administrador);
        if (usuario.Grupo?.Atendente == true) perfis.Add(Perfis.Atendente);
        return perfis;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Senha do usuário {UsuarioId} migrada para PBKDF2")]
    private static partial void LogSenhaMigrada(ILogger logger, long usuarioId);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Não foi possível migrar a senha do usuário {UsuarioId} para PBKDF2. Verifique se o script 001_aumentar_coluna_senha.sql foi executado")]
    private static partial void LogFalhaMigracao(ILogger logger, Exception exception, long usuarioId);
}
