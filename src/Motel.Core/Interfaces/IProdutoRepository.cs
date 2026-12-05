using Motel.Core.Entities;

namespace Motel.Core.Interfaces;

public interface IProdutoRepository
{
    Task<IReadOnlyList<Produto>> ListarAsync(bool incluirInativos, string? busca, CancellationToken cancellationToken = default);
    Task<Produto?> ObterAsync(short id, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<short, Produto>> ObterVariosAsync(IEnumerable<short> ids, CancellationToken cancellationToken = default);
    Task<bool> ExisteDescricaoAsync(string descricao, short? ignorarId, CancellationToken cancellationToken = default);
    Task<bool> ExisteGrupoAsync(short grupoId, CancellationToken cancellationToken = default);
    void Adicionar(Produto produto);
}
