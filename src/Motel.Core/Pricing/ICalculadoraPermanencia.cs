using Motel.Core.Enums;

namespace Motel.Core.Pricing;

public interface ICalculadoraPermanencia
{
    ResultadoPermanencia Calcular(IReadOnlyList<FaixaPreco> faixas, DateTime entrada, DateTime saida, TipoPeriodo tipo);
}
