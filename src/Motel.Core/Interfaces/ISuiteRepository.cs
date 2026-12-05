using Motel.Core.Entities;

namespace Motel.Core.Interfaces;

public interface ISuiteRepository
{
    /// <summary>Suítes com categoria, na ordem do painel.</summary>
    Task<IReadOnlyList<Suite>> ListarAsync(CancellationToken cancellationToken = default);
    Task<Suite?> ObterAsync(short id, CancellationToken cancellationToken = default);
}
