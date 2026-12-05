using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;

namespace Motel.Infra.Repositories;

public sealed class SuiteRepository(MotelDbContext contexto) : ISuiteRepository
{
    public async Task<IReadOnlyList<Suite>> ListarAsync(CancellationToken cancellationToken = default)
        => await contexto.Suites.AsNoTracking()
            .Include(s => s.Categoria)
            .OrderBy(s => s.Celula).ThenBy(s => s.Id)
            .ToListAsync(cancellationToken);

    public Task<Suite?> ObterAsync(short id, CancellationToken cancellationToken = default)
        => contexto.Suites.Include(s => s.Categoria).FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
}
