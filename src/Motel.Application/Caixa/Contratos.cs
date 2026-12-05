using System.ComponentModel.DataAnnotations;

namespace Motel.Application.Caixa;

public sealed record AbrirCaixaRequest(
    [Range(typeof(decimal), "0", "999999.99")] decimal ValorInicial,
    [MaxLength(2)] string? Turno);

public sealed record LancamentoCaixaRequest(
    [Range(typeof(decimal), "0.01", "999999.99")] decimal Valor,
    [Required, MaxLength(90)] string Historico);

public sealed record TotalTipoPagamentoDto(short? TipoPagamentoId, decimal Entradas, decimal Saidas, decimal Saldo);

public sealed record CaixaDto(
    string CaixaId, string ContaId, string? Turno, bool Aberto, DateTime? Abertura, DateTime? Fechamento,
    int OsAbertas, int OsFechadas, decimal Entradas, decimal Saidas, decimal Saldo,
    IReadOnlyList<TotalTipoPagamentoDto> PorTipoPagamento);
