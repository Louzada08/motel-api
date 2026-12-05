using Motel.Core.Common;
using Motel.Core.Enums;

namespace Motel.Core.Entities;

/// <summary>Dados de um novo lançamento de caixa.</summary>
public sealed record NovoLancamento(
    NaturezaLancamento Natureza,
    decimal Valor,
    string Historico,
    string? PlanoContaCodigo,
    short? TipoPagamentoId,
    long? CentroCustoId,
    long? PessoaId,
    long? ComandaId = null);

/// <summary>
/// Lançamento no caixa (TB_MOVTO_CAIXA). Os relatórios legados (VwMovtoCaixaAtendimento) fazem
/// INNER JOIN com plano de contas, centro de custo e pessoa: lançamento sem esses dados some dos relatórios.
/// </summary>
public sealed class MovimentoCaixa
{
    public long Id { get; private set; }
    public DateOnly DataMovimento { get; private set; }
    public DateTime? DataHoraMovimento { get; private set; }
    public string? Historico { get; private set; }
    public NaturezaLancamento Natureza { get; private set; }
    public decimal Valor { get; private set; }
    public long? UsuarioId { get; private set; }
    public string ContaId { get; private set; } = string.Empty;
    public string? CaixaId { get; private set; }
    public string? Turno { get; private set; }
    public string? PlanoContaCodigo { get; private set; }
    public short? TipoPagamentoId { get; private set; }
    public long? PessoaId { get; private set; }
    public long? CentroCustoId { get; private set; }
    /// <summary>OS ou comanda de origem (FD_COMANDA_ID).</summary>
    public long? ComandaId { get; private set; }
    public bool Pago { get; private set; }
    public DateOnly? DataBaixa { get; private set; }
    public DateOnly? DataVencimento { get; private set; }
    public decimal? ValorBaixa { get; private set; }

    private MovimentoCaixa() { }

    public static MovimentoCaixa Lancar(SessaoCaixa caixa, NovoLancamento dados, DateTime dataHora, long usuarioId)
    {
        ArgumentNullException.ThrowIfNull(caixa);
        ArgumentNullException.ThrowIfNull(dados);
        caixa.ExigirAberta();
        if (dados.Valor <= 0)
            throw new RegraNegocioException("O valor do lançamento deve ser maior que zero.");

        var data = DateOnly.FromDateTime(dataHora);
        return new MovimentoCaixa
        {
            DataMovimento = data,
            DataHoraMovimento = dataHora,
            DataBaixa = data,
            DataVencimento = data,
            Historico = Guard.TextoObrigatorio(dados.Historico, "Histórico", 90),
            Natureza = dados.Natureza,
            Valor = dados.Valor,
            ValorBaixa = dados.Valor,
            UsuarioId = usuarioId,
            ContaId = caixa.ContaId,
            CaixaId = caixa.Id,
            Turno = caixa.Turno,
            PlanoContaCodigo = dados.PlanoContaCodigo,
            TipoPagamentoId = dados.TipoPagamentoId,
            CentroCustoId = dados.CentroCustoId,
            PessoaId = dados.PessoaId,
            ComandaId = dados.ComandaId,
            Pago = true,
        };
    }

    public decimal ValorComSinal => Natureza == NaturezaLancamento.Credito ? Valor : -Valor;
}
