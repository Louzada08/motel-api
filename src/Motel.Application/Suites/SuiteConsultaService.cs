using Motel.Application.Common;
using Motel.Core.Interfaces;

namespace Motel.Application.Suites;

public interface ISuiteConsultaService
{
    Task<IReadOnlyList<SuitePainelDto>> ListarPainelAsync(CancellationToken cancellationToken = default);
    Task<SuitePainelDto> ObterAsync(short id, CancellationToken cancellationToken = default);
}

public sealed class SuiteConsultaService(ISuiteRepository suites, IOrdemServicoRepository ordensServico)
    : ISuiteConsultaService
{
    public async Task<IReadOnlyList<SuitePainelDto>> ListarPainelAsync(CancellationToken cancellationToken = default)
    {
        var lista = await suites.ListarAsync(cancellationToken);
        var ordens = await ordensServico.ObterVariasAsync(
            lista.Where(s => s.PossuiOrdemServico).Select(s => (long)s.OrdemServicoAtualId), cancellationToken);

        return lista
            .Select(s => SuitePainelDto.De(s, ordens.GetValueOrDefault(s.OrdemServicoAtualId)))
            .ToList();
    }

    public async Task<SuitePainelDto> ObterAsync(short id, CancellationToken cancellationToken = default)
    {
        var suite = await suites.ObterAsync(id, cancellationToken) ?? throw new NaoEncontradoException("Suíte", id);
        var os = suite.PossuiOrdemServico
            ? await ordensServico.ObterAsync(suite.OrdemServicoAtualId, cancellationToken)
            : null;
        return SuitePainelDto.De(suite, os);
    }
}
