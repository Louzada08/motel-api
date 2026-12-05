using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Motel.Application.Suites;
using Motel.InfraIOC;

namespace Motel.API.Controllers;

[ApiController]
[Route("api/suites")]
[Authorize(Policy = DependencyInjection.PoliticaAtendimento)]
public sealed class SuitesController(
    ISuiteConsultaService consulta,
    ICheckInService checkIn,
    ISuiteOperacaoService operacoes) : ControllerBase
{
    /// <summary>Painel de suítes com status e a OS em andamento.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SuitePainelDto>>> Listar(CancellationToken cancellationToken)
        => Ok(await consulta.ListarPainelAsync(cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<SuitePainelDto>> Obter(short id, CancellationToken cancellationToken)
        => Ok(await consulta.ObterAsync(id, cancellationToken));

    /// <summary>Entrada do cliente: abre a OS (a suíte precisa estar livre e o caixa aberto).</summary>
    [HttpPost("{id}/entrada")]
    public async Task<ActionResult<OperacaoSuiteDto>> RegistrarEntrada(short id, AbrirOrdemServicoRequest request, CancellationToken cancellationToken)
        => Ok(await checkIn.AbrirOrdemServicoAsync(id, request, cancellationToken));

    /// <summary>Cliente pediu a conta: registra a saída e calcula o uso. A suíte vai para vistoria.</summary>
    [HttpPost("{id}/saida")]
    public async Task<ActionResult<OperacaoSuiteDto>> SolicitarSaida(short id, SolicitarSaidaRequest request, CancellationToken cancellationToken)
        => Ok(await operacoes.SolicitarSaidaAsync(id, request, cancellationToken));

    /// <summary>Desfaz a saída (o cliente continuou na suíte).</summary>
    [HttpPost("{id}/reabertura")]
    public async Task<ActionResult<OperacaoSuiteDto>> Reabrir(short id, CancellationToken cancellationToken)
        => Ok(await operacoes.ReabrirAsync(id, cancellationToken));

    [HttpPost("{id}/vistoria")]
    public async Task<ActionResult<OperacaoSuiteDto>> ConcluirVistoria(short id, CancellationToken cancellationToken)
        => Ok(await operacoes.ConcluirVistoriaAsync(id, cancellationToken));

    [HttpPost("{id}/limpeza")]
    public async Task<ActionResult<OperacaoSuiteDto>> IniciarLimpeza(short id, CancellationToken cancellationToken)
        => Ok(await operacoes.IniciarLimpezaAsync(id, cancellationToken));

    [HttpPost("{id}/liberacao")]
    public async Task<ActionResult<OperacaoSuiteDto>> Liberar(short id, CancellationToken cancellationToken)
        => Ok(await operacoes.LiberarAsync(id, cancellationToken));

    [HttpPost("{id}/manutencao")]
    public async Task<ActionResult<OperacaoSuiteDto>> ColocarEmManutencao(short id, CancellationToken cancellationToken)
        => Ok(await operacoes.ColocarEmManutencaoAsync(id, cancellationToken));

    [HttpDelete("{id}/manutencao")]
    public async Task<ActionResult<OperacaoSuiteDto>> RetirarDaManutencao(short id, CancellationToken cancellationToken)
        => Ok(await operacoes.RetirarDaManutencaoAsync(id, cancellationToken));
}
