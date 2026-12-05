using Motel.Core.Entities;

namespace Motel.Core.Interfaces;

public interface ICaixaRepository
{
    Task<SessaoCaixa?> ObterAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MovimentoCaixa>> ListarMovimentosAsync(string caixaId, CancellationToken cancellationToken = default);
    void Adicionar(SessaoCaixa sessao);
    void AdicionarMovimento(MovimentoCaixa movimento);
}
