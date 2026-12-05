using Motel.Core.Entities;

namespace Motel.Core.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorLoginAsync(string login, CancellationToken cancellationToken = default);
}
