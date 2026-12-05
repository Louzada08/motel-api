namespace Motel.Core.Pricing;

public sealed record ResultadoPermanencia(decimal Valor, TimeSpan Tempo, string? Descricao)
{
    public static ResultadoPermanencia SemTabela(TimeSpan tempo) =>
        new(0, tempo, "Nenhuma tabela de preço encontrada para a categoria/horário.");
}
