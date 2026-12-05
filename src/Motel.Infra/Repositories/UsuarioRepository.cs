using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;

namespace Motel.Infra.Repositories;

public sealed class UsuarioRepository(MotelDbContext contexto) : IUsuarioRepository
{
    public Task<Usuario?> ObterPorLoginAsync(string login, CancellationToken cancellationToken = default)
        => contexto.Usuarios.Include(u => u.Grupo).FirstOrDefaultAsync(u => u.Login == login, cancellationToken);
}
