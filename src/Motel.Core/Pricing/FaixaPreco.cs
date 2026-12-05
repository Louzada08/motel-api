namespace Motel.Core.Pricing;

/// <summary>
/// Uma linha da tabela de preços (TB_PERIODO + TB_PRECO), já com os valores de promoção resolvidos.
/// Os campos de hora do legado são datetime e aqui ficam só com a hora do dia.
/// </summary>
public sealed record FaixaPreco
{
    public required string NomeRegra { get; init; }
    /// <summary>PER_TIPO_PERNOITE: true = período fixo (começa em horário definido); false = livre.</summary>
    public required bool PeriodoFixo { get; init; }
    public required TimeSpan Tolerancia { get; init; }
    public required decimal ValorPernoite { get; init; }
    public required decimal ValorDiaria { get; init; }
    /// <summary>PRE_PERIODO_MINIMO: tempo máximo coberto por esta faixa com adicionais.</summary>
    public required TimeSpan PeriodoMinimo { get; init; }
    public required TimeSpan HoraInicial { get; init; }
    public required TimeSpan HoraFinal { get; init; }
    public required TimeSpan Permanencia { get; init; }
    public required decimal ValorPermanencia { get; init; }
    public required TimeSpan IntervaloAdicional { get; init; }
    public required decimal ValorAdicional { get; init; }

    /// <summary>
    /// Usa os valores promocionais quando FD_QTDHS_PER_PROMOCAO tem hora diferente de zero (regra do legado).
    /// </summary>
    public static (TimeSpan Permanencia, decimal Valor, TimeSpan Intervalo, decimal ValorAdicional) ResolverPromocao(
        TimeSpan permanencia, decimal valor, TimeSpan intervalo, decimal valorAdicional,
        TimeSpan? permanenciaPromocao, decimal? valorPromocao, TimeSpan? intervaloPromocao, decimal? valorAdicionalPromocao)
    {
        if (permanenciaPromocao is { Hours: > 0 } promo)
            return (promo, valorPromocao ?? 0, intervaloPromocao ?? TimeSpan.Zero, valorAdicionalPromocao ?? 0);

        return (permanencia, valor, intervalo, valorAdicional);
    }
}
