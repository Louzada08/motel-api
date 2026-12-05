using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Motel.Application.Autenticacao;

namespace Motel.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAutenticacaoService autenticacao) : ControllerBase
{
    /// <summary>Autentica com o login e a senha do sistema atual e devolve um token JWT.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(Program.PoliticaLimiteLogin)]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
        => Ok(await autenticacao.LoginAsync(request, cancellationToken));
}
