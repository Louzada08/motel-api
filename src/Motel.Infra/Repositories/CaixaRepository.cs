using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Persistence;

namespace Motel.Infra.Repositories;

public sealed class CaixaRepository(MotelDbContext contexto) : ICaixaRepository
{
    public Task<SessaoCaixa?> ObterAsync(string id, CancellationToken cancellationToken = default)
        => contexto.SessoesCaixa.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MovimentoCaixa>> ListarMovimentosAsync(string caixaId, CancellationToken cancellationToken = default)
    {
        // Inclui os lançamentos ainda não salvos (ex.: logo após abrir o caixa na mesma requisição).
        var salvos = await contexto.MovimentosCaixa.AsNoTracking()
            .Where(m => m.CaixaId == caixaId)
            .ToListAsync(cancellationToken);
        var pendentes = contexto.ChangeTracker.Entries<MovimentoCaixa>()
            .Where(e => e.State == EntityState.Added && e.Entity.CaixaId == caixaId)
            .Select(e => e.Entity);
        return [.. salvos, .. pendentes];
    }

    public void Adicionar(SessaoCaixa sessao) => contexto.SessoesCaixa.Add(sessao);

    public void AdicionarMovimento(MovimentoCaixa movimento) => contexto.MovimentosCaixa.Add(movimento);
}
