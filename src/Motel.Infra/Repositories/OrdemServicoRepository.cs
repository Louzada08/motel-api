using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;

namespace Motel.Infra.Repositories;

public sealed class OrdemServicoRepository(MotelDbContext contexto) : IOrdemServicoRepository
{
    public Task<OrdemServico?> ObterAsync(long id, CancellationToken cancellationToken = default)
        => contexto.OrdensServico.Include(o => o.Itens).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyDictionary<long, OrdemServico>> ObterVariasAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        var lista = ids.Distinct().ToList();
        if (lista.Count == 0)
            return new Dictionary<long, OrdemServico>();

        return await contexto.OrdensServico.AsNoTracking()
            .Where(o => lista.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, cancellationToken);
    }

    public void Adicionar(OrdemServico ordemServico) => contexto.OrdensServico.Add(ordemServico);
}
