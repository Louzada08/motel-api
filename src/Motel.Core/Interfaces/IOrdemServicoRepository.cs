using Motel.Core.Entities;

namespace Motel.Core.Interfaces;

public interface IOrdemServicoRepository
{
    Task<OrdemServico?> ObterAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<long, OrdemServico>> ObterVariasAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);
    void Adicionar(OrdemServico ordemServico);
}
