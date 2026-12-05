using Motel.Core.Entities;

namespace Motel.Core.Interfaces;

public interface ICategoriaRepository
{
    Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken cancellationToken = default);
    Task<Categoria?> ObterAsync(short id, CancellationToken cancellationToken = default);
    Task<bool> PossuiSuitesAsync(short id, CancellationToken cancellationToken = default);
    void Adicionar(Categoria categoria);
    void Remover(Categoria categoria);
}
