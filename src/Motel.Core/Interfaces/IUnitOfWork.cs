namespace Motel.Core.Interfaces;

public interface IUnitOfWork
{
    Task<int> SalvarAsync(CancellationToken cancellationToken = default);

    /// <summary>Executa a operação numa transação; usado quando um ID gerado precisa ser lido no meio do caminho.</summary>
    Task ExecutarEmTransacaoAsync(Func<CancellationToken, Task> operacao, CancellationToken cancellationToken = default);
}
