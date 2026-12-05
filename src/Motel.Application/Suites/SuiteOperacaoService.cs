using Motel.Application.Common;
using Motel.Application.OrdensServico;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Interfaces;

namespace Motel.Application.Suites;

/// <summary>Mudanças de status da suíte depois da entrada: saída, vistoria, limpeza, liberação e manutenção.</summary>
public interface ISuiteOperacaoService
{
    Task<OperacaoSuiteDto> SolicitarSaidaAsync(short suiteId, SolicitarSaidaRequest request, CancellationToken cancellationToken = default);
    Task<OperacaoSuiteDto> ReabrirAsync(short suiteId, CancellationToken cancellationToken = default);
    Task<OperacaoSuiteDto> ConcluirVistoriaAsync(short suiteId, CancellationToken cancellationToken = default);
    Task<OperacaoSuiteDto> IniciarLimpezaAsync(short suiteId, CancellationToken cancellationToken = default);
    Task<OperacaoSuiteDto> LiberarAsync(short suiteId, CancellationToken cancellationToken = default);
    Task<OperacaoSuiteDto> ColocarEmManutencaoAsync(short suiteId, CancellationToken cancellationToken = default);
    Task<OperacaoSuiteDto> RetirarDaManutencaoAsync(short suiteId, CancellationToken cancellationToken = default);
}

public sealed class SuiteOperacaoService(
    ISuiteRepository suites,
    IOrdemServicoRepository ordensServico,
    IValorUsoService valorUso,
    IUsuarioAtual usuarioAtual,
    TimeProvider relogio,
    IUnitOfWork unitOfWork) : ISuiteOperacaoService
{
    public async Task<OperacaoSuiteDto> SolicitarSaidaAsync(short suiteId, SolicitarSaidaRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var suite = await ObterSuiteAsync(suiteId, cancellationToken);
        var os = await ObterOrdemAtualAsync(suite, cancellationToken);

        suite.SolicitarSaida();
        var agora = Agora();
        var resultado = await valorUso.CalcularAsync(os, agora, request.TipoPeriodo, cancellationToken);
        os.RegistrarSaida(agora, resultado.Valor, resultado.Descricao);

        return await SalvarAsync(suite, cancellationToken);
    }

    public async Task<OperacaoSuiteDto> ReabrirAsync(short suiteId, CancellationToken cancellationToken = default)
    {
        var suite = await ObterSuiteAsync(suiteId, cancellationToken);
        var os = await ObterOrdemAtualAsync(suite, cancellationToken);

        suite.Reabrir();
        os.CancelarSaida();
        return await SalvarAsync(suite, cancellationToken);
    }

    public async Task<OperacaoSuiteDto> ConcluirVistoriaAsync(short suiteId, CancellationToken cancellationToken = default)
    {
        var suite = await ObterSuiteAsync(suiteId, cancellationToken);
        var os = await ObterOrdemAtualAsync(suite, cancellationToken);

        suite.ConcluirVistoria();
        os.RegistrarVistoria(usuarioAtual.Id);
        return await SalvarAsync(suite, cancellationToken);
    }

    public async Task<OperacaoSuiteDto> IniciarLimpezaAsync(short suiteId, CancellationToken cancellationToken = default)
    {
        var suite = await ObterSuiteAsync(suiteId, cancellationToken);
        var os = await ObterOrdemAtualAsync(suite, cancellationToken);
        if (!os.Fechada)
            throw new RegraNegocioException("A limpeza só pode começar depois do pagamento da OS.");

        suite.IniciarLimpeza();
        os.RegistrarInicioLimpeza(usuarioAtual.Id, Agora());
        return await SalvarAsync(suite, cancellationToken);
    }

    public async Task<OperacaoSuiteDto> LiberarAsync(short suiteId, CancellationToken cancellationToken = default)
    {
        var suite = await ObterSuiteAsync(suiteId, cancellationToken);
        if (suite.PossuiOrdemServico)
        {
            var os = await ObterOrdemAtualAsync(suite, cancellationToken);
            os.RegistrarFimLimpeza(usuarioAtual.Id, Agora());
        }

        suite.Liberar();
        return await SalvarAsync(suite, cancellationToken);
    }

    public async Task<OperacaoSuiteDto> ColocarEmManutencaoAsync(short suiteId, CancellationToken cancellationToken = default)
    {
        var suite = await ObterSuiteAsync(suiteId, cancellationToken);
        suite.ColocarEmManutencao();
        return await SalvarAsync(suite, cancellationToken);
    }

    public async Task<OperacaoSuiteDto> RetirarDaManutencaoAsync(short suiteId, CancellationToken cancellationToken = default)
    {
        var suite = await ObterSuiteAsync(suiteId, cancellationToken);
        suite.RetirarDaManutencao();
        return await SalvarAsync(suite, cancellationToken);
    }

    private async Task<Suite> ObterSuiteAsync(short id, CancellationToken cancellationToken)
        => await suites.ObterAsync(id, cancellationToken) ?? throw new NaoEncontradoException("Suíte", id);

    private async Task<OrdemServico> ObterOrdemAtualAsync(Suite suite, CancellationToken cancellationToken)
    {
        if (!suite.PossuiOrdemServico)
            throw new RegraNegocioException($"A suíte {suite.Id} não possui ordem de serviço em andamento.");
        return await ordensServico.ObterOuFalharAsync(suite.OrdemServicoAtualId, cancellationToken);
    }

    private async Task<OperacaoSuiteDto> SalvarAsync(Suite suite, CancellationToken cancellationToken)
    {
        await unitOfWork.SalvarAsync(cancellationToken);
        return new OperacaoSuiteDto(suite.Id, suite.Status, suite.PossuiOrdemServico ? suite.OrdemServicoAtualId : null);
    }

    private DateTime Agora() => relogio.GetLocalNow().DateTime;
}
