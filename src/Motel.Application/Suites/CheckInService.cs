using Motel.Application.Common;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Interfaces;

namespace Motel.Application.Suites;

/// <summary>Entrada do cliente: abre a OS e ocupa a suíte (antigo PPD311_Abre_OS).</summary>
public interface ICheckInService
{
    Task<OperacaoSuiteDto> AbrirOrdemServicoAsync(short suiteId, AbrirOrdemServicoRequest request,
        CancellationToken cancellationToken = default);
}

public sealed class CheckInService(
    ISuiteRepository suites,
    IOrdemServicoRepository ordensServico,
    ICaixaRepository caixas,
    IParametrosRepository parametrosRepository,
    IUsuarioAtual usuarioAtual,
    TimeProvider relogio,
    IUnitOfWork unitOfWork) : ICheckInService
{
    public async Task<OperacaoSuiteDto> AbrirOrdemServicoAsync(short suiteId, AbrirOrdemServicoRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var parametros = await parametrosRepository.ObterAsync(cancellationToken);
        var caixaId = parametros.ExigirCaixaAberto();
        var caixa = await caixas.ObterAsync(caixaId, cancellationToken)
            ?? throw new NaoEncontradoException("Caixa", caixaId);
        caixa.ExigirAberta();

        var suite = await suites.ObterAsync(suiteId, cancellationToken)
            ?? throw new NaoEncontradoException("Suíte", suiteId);
        if (!suite.EstaLivre)
            throw new RegraNegocioException($"A suíte {suiteId} não está livre (status: {suite.Status}).");

        var os = OrdemServico.Abrir(suite.Id, relogio.GetLocalNow().DateTime, caixa.Id, caixa.Turno, usuarioAtual.Id,
            request.Placa, request.Veiculo, request.Cliente, request.VaiPernoitar);

        // A suíte guarda o número da OS, que só existe depois do INSERT: tudo numa transação só.
        await unitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            ordensServico.Adicionar(os);
            await unitOfWork.SalvarAsync(ct);

            suite.Ocupar(os.Id);
            caixa.RegistrarOsAberta();
            await unitOfWork.SalvarAsync(ct);
        }, cancellationToken);

        return new OperacaoSuiteDto(suite.Id, suite.Status, os.Id);
    }
}
