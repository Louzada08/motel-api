using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;

namespace Motel.Infra.Repositories;

public sealed class ProdutoRepository(MotelDbContext contexto) : IProdutoRepository
{
    public async Task<IReadOnlyList<Produto>> ListarAsync(bool incluirInativos, string? busca, CancellationToken cancellationToken = default)
    {
        var consulta = contexto.Produtos.AsNoTracking();
        if (!incluirInativos)
            consulta = consulta.Where(p => !p.Inativo);
        if (!string.IsNullOrWhiteSpace(busca))
            consulta = consulta.Where(p => p.Descricao.Contains(busca.Trim()));

        return await consulta.OrderBy(p => p.Descricao).ToListAsync(cancellationToken);
    }

    public Task<Produto?> ObterAsync(short id, CancellationToken cancellationToken = default)
        => contexto.Produtos.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyDictionary<short, Produto>> ObterVariosAsync(IEnumerable<short> ids, CancellationToken cancellationToken = default)
    {
        var lista = ids.Distinct().ToList();
        if (lista.Count == 0)
            return new Dictionary<short, Produto>();

        return await contexto.Produtos.AsNoTracking()
            .Where(p => lista.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);
    }

    public Task<bool> ExisteDescricaoAsync(string descricao, short? ignorarId, CancellationToken cancellationToken = default)
        => contexto.Produtos.AnyAsync(p => p.Descricao == descricao && (ignorarId == null || p.Id != ignorarId), cancellationToken);

    public Task<bool> ExisteGrupoAsync(short grupoId, CancellationToken cancellationToken = default)
        => contexto.GruposProduto.AnyAsync(g => g.Id == grupoId, cancellationToken);

    public void Adicionar(Produto produto) => contexto.Produtos.Add(produto);
}
