namespace Motel.Application.Autenticacao;

public interface IAutenticacaoService
{
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
