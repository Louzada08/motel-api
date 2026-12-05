using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;

namespace Motel.Infra.Repositories;

public sealed class CategoriaRepository(MotelDbContext contexto) : ICategoriaRepository
{
    public async Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken cancellationToken = default)
        => await contexto.Categorias.AsNoTracking().OrderBy(c => c.Nome).ToListAsync(cancellationToken);

    public Task<Categoria?> ObterAsync(short id, CancellationToken cancellationToken = default)
        => contexto.Categorias.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<bool> PossuiSuitesAsync(short id, CancellationToken cancellationToken = default)
        => contexto.Suites.AnyAsync(s => s.CategoriaId == id, cancellationToken);

    public void Adicionar(Categoria categoria) => contexto.Categorias.Add(categoria);

    public void Remover(Categoria categoria) => contexto.Categorias.Remove(categoria);
}
