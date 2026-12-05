using Motel.Core.Enums;
using Motel.Core.Pricing;

namespace Motel.Core.Interfaces;

public interface ITabelaPrecoRepository
{
    /// <summary>
    /// Faixas que valem para a categoria, o dia da semana e a hora de entrada (antiga procedure USP_TABELA_PRECO).
    /// </summary>
    Task<IReadOnlyList<FaixaPreco>> ObterFaixasAsync(short categoriaId, DateTime entrada, TipoPeriodo tipo,
        CancellationToken cancellationToken = default);
}
