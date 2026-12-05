using Microsoft.EntityFrameworkCore;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;

namespace Motel.Infra.Repositories;

public sealed class ParametrosRepository(MotelDbContext contexto) : IParametrosRepository
{
    public async Task<ParametrosSistema> ObterAsync(CancellationToken cancellationToken = default)
        => await contexto.Parametros.OrderBy(p => p.Cnpj).FirstOrDefaultAsync(cancellationToken)
           ?? throw new RegraNegocioException("Os parâmetros do sistema (TB_PARAMETROS) não estão cadastrados.");
}
