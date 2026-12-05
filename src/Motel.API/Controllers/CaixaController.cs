using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Motel.Application.Caixa;
using Motel.InfraIOC;

namespace Motel.API.Controllers;

[ApiController]
[Route("api/caixa")]
[Authorize(Policy = DependencyInjection.PoliticaAtendimento)]
public sealed class CaixaController(ICaixaService caixa) : ControllerBase
{
    /// <summary>Caixa atual com saldo por tipo de pagamento.</summary>
    [HttpGet("atual")]
    public async Task<ActionResult<CaixaDto>> ObterAtual(CancellationToken cancellationToken)
        => Ok(await caixa.ObterAtualAsync(cancellationToken));

    [HttpPost("abertura")]
    public async Task<ActionResult<CaixaDto>> Abrir(AbrirCaixaRequest request, CancellationToken cancellationToken)
        => Ok(await caixa.AbrirAsync(request, cancellationToken));

    [HttpPost("fechamento")]
    public async Task<ActionResult<CaixaDto>> Fechar(CancellationToken cancellationToken)
        => Ok(await caixa.FecharAsync(cancellationToken));

    [HttpPost("sangrias")]
    public async Task<ActionResult<CaixaDto>> LancarSangria(LancamentoCaixaRequest request, CancellationToken cancellationToken)
        => Ok(await caixa.LancarSangriaAsync(request, cancellationToken));

    [HttpPost("reforcos")]
    public async Task<ActionResult<CaixaDto>> LancarReforco(LancamentoCaixaRequest request, CancellationToken cancellationToken)
        => Ok(await caixa.LancarReforcoAsync(request, cancellationToken));
}
