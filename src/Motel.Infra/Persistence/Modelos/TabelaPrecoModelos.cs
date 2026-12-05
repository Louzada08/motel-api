namespace Motel.Infra.Persistence.Modelos;

/// <summary>TB_PERIODO: regra por categoria, dia da semana e horário (somente leitura).</summary>
public sealed class PeriodoModelo
{
    public short Id { get; set; }
    public short CategoriaId { get; set; }
    public short DiaSemanaInicial { get; set; }
    public short DiaSemanaFinal { get; set; }
    public DateTime HoraInicial { get; set; }
    public DateTime HoraFinal { get; set; }
    public short TipoPeriodo { get; set; }
    public bool PeriodoFixo { get; set; }
    public DateTime? Tolerancia { get; set; }
    public decimal? ValorPernoite { get; set; }
    public decimal? ValorDiaria { get; set; }
    public string? NomeRegra { get; set; }
}

/// <summary>TB_PRECO: faixas de preço de um período (somente leitura).</summary>
public sealed class PrecoModelo
{
    public short Id { get; set; }
    public short PeriodoId { get; set; }
    public DateTime HoraInicial { get; set; }
    public DateTime HoraFinal { get; set; }
    public string? PeriodoMinimo { get; set; }
    public DateTime Permanencia { get; set; }
    public decimal ValorPermanencia { get; set; }
    public DateTime IntervaloAdicional { get; set; }
    public decimal ValorAdicional { get; set; }
    public DateTime? PermanenciaPromocao { get; set; }
    public decimal? ValorPermanenciaPromocao { get; set; }
    public DateTime? IntervaloAdicionalPromocao { get; set; }
    public decimal? ValorAdicionalPromocao { get; set; }
}
