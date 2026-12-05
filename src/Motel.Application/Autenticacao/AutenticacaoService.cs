using Motel.Application.Common;
using Motel.Core.Entities;
using Motel.Core.Interfaces;

namespace Motel.Application.Autenticacao;

public sealed class AutenticacaoService(
    IUsuarioRepository usuarios,
    ISenhaHasher senhaHasher,
    IGeradorToken geradorToken,
    IUnitOfWork unitOfWork) : IAutenticacaoService
{
    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var usuario = await usuarios.ObterPorLoginAsync(request.Login.Trim(), cancellationToken)
            ?? throw new CredenciaisInvalidasException();

        var resultado = senhaHasher.Verificar(request.Senha, usuario.SenhaHash);
        if (resultado == ResultadoVerificacaoSenha.Invalida)
            throw new CredenciaisInvalidasException();

        if (resultado == ResultadoVerificacaoSenha.ValidaPrecisaAtualizar
            && senhaHasher.GerarHashAtualizado(request.Senha) is { } novoHash)
        {
            usuario.AlterarSenhaHash(novoHash);
            await unitOfWork.SalvarAsync(cancellationToken);
        }

        return geradorToken.Gerar(usuario, ObterPerfis(usuario));
    }

    private static List<string> ObterPerfis(Usuario usuario)
    {
        var perfis = new List<string>();
        if (usuario.Grupo?.Administrador == true) perfis.Add(Perfis.Administrador);
        if (usuario.Grupo?.Atendente == true) perfis.Add(Perfis.Atendente);
        return perfis;
    }
}
