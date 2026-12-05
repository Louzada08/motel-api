using Motel.Core.Entities;

namespace Motel.Core.Interfaces;

public interface IParametrosRepository
{
    /// <summary>Lê o registro único de parâmetros; erro se não estiver cadastrado.</summary>
    Task<ParametrosSistema> ObterAsync(CancellationToken cancellationToken = default);
}
