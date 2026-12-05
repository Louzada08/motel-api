using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Motel.Application.OrdensServico;
using Motel.Core.Enums;
using Motel.InfraIOC;

namespace Motel.API.Controllers;

[ApiController]
[Route("api/ordens-servico")]
[Authorize(Policy = DependencyInjection.PoliticaAtendimento)]
public sealed class OrdensServicoController(
    IOrdemServicoConsultaService consulta,
    IConsumoService consumo,
    IPagamentoService pagamento) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<OrdemServicoDto>> Obter(long id, CancellationToken cancellationToken)
        => Ok(await consulta.ObterAsync(id, cancellationToken));

    /// <summary>Prévia da conta. Sem saída registrada, o uso é calculado até agora.</summary>
    [HttpGet("{id}/conta")]
    public async Task<ActionResult<ContaDto>> ObterConta(long id, [FromQuery] TipoPeriodo? tipoPeriodo, CancellationToken cancellationToken)
        => Ok(await consulta.ObterContaAsync(id, tipoPeriodo, cancellationToken));

    /// <summary>Lança consumo na OS e baixa o estoque da recepção.</summary>
    [HttpPost("{id}/itens")]
    public async Task<ActionResult<OrdemServicoDto>> LancarItem(long id, LancarItemRequest request, CancellationToken cancellationToken)
        => Ok(await consumo.LancarItemAsync(id, request, cancellationToken));

    /// <summary>Estorna consumo da OS e devolve ao estoque da recepção.</summary>
    [HttpDelete("{id}/itens/{produtoId}")]
    public async Task<ActionResult<OrdemServicoDto>> RemoverItem(long id, short produtoId,
        [FromQuery, Range(1, 999)] short quantidade, CancellationToken cancellationToken)
        => Ok(await consumo.RemoverItemAsync(id, produtoId, quantidade, cancellationToken));

    /// <summary>Recebe o pagamento, fecha a OS e lança no caixa.</summary>
    [HttpPost("{id}/pagamento")]
    public async Task<ActionResult<RecebimentoDto>> ReceberPagamento(long id, PagamentoRequest request, CancellationToken cancellationToken)
        => Ok(await pagamento.ReceberAsync(id, request, cancellationToken));
}
