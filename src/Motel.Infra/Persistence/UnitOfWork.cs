using Microsoft.EntityFrameworkCore;
using Motel.Core.Interfaces;

namespace Motel.Infra.Persistence;

public sealed class UnitOfWork(MotelDbContext contexto) : IUnitOfWork
{
    public Task<int> SalvarAsync(CancellationToken cancellationToken = default)
        => contexto.SaveChangesAsync(cancellationToken);

    public async Task ExecutarEmTransacaoAsync(Func<CancellationToken, Task> operacao, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operacao);
        var estrategia = contexto.Database.CreateExecutionStrategy();
        await estrategia.ExecuteAsync(async ct =>
        {
            await using var transacao = await contexto.Database.BeginTransactionAsync(ct);
            await operacao(ct);
            await transacao.CommitAsync(ct);
        }, cancellationToken);
    }
}
