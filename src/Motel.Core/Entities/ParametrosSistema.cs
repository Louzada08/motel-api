using System.Globalization;
using Motel.Core.Common;
using Motel.Core.Enums;

namespace Motel.Core.Entities;

/// <summary>Parâmetros gerais do estabelecimento (TB_PARAMETROS, registro único).</summary>
public sealed class ParametrosSistema
{
    public string Cnpj { get; private set; } = string.Empty;
    public string? RazaoSocial { get; private set; }
    public string? NomeFantasia { get; private set; }
    public string? ContaFrenteCaixa { get; private set; }
    public string? UltimoCaixaId { get; private set; }
    public string? Turno { get; private set; }
    public bool? CaixaFechado { get; private set; }
    public DateTime? DataUltimaAbertura { get; private set; }
    public short? TipoPagamentoDinheiroId { get; private set; }
    public short? TipoPagamentoDebitoId { get; private set; }
    public short? TipoPagamentoCreditoId { get; private set; }
    public short? TipoPagamentoCarteiraId { get; private set; }
    public short? TipoPagamentoCortesiaId { get; private set; }
    /// <summary>PAR_CXINICIO: tipo de pagamento usado no lançamento de caixa inicial.</summary>
    public short? TipoPagamentoCaixaInicialId { get; private set; }
    /// <summary>PAR_IDCLIENTE: pessoa padrão dos lançamentos do frente de caixa.</summary>
    public long? ClientePadraoId { get; private set; }
    public long? CentroCustoVendaId { get; private set; }
    public long? CentroCustoDespesaId { get; private set; }
    public string? PlanoContaVendaServicos { get; private set; }
    public string? PlanoContaCaixaInicial { get; private set; }
    public string? PlanoContaSangria { get; private set; }
    public string? PlanoContaReforco { get; private set; }
    /// <summary>PAR_CTRL_LIMPEZA = 'S'.</summary>
    public string ControleLimpeza { get; private set; } = "N";
    /// <summary>PAR_ESTNEGATIVO = 'S'.</summary>
    public string? EstoqueNegativo { get; private set; }

    private ParametrosSistema() { }

    /// <summary>Configuração inicial do estabelecimento (caixa começa fechado).</summary>
    public static ParametrosSistema Criar(string cnpj, string contaFrenteCaixa, bool controlaLimpeza,
        bool permiteEstoqueNegativo = false)
    {
        return new ParametrosSistema
        {
            Cnpj = Guard.TextoObrigatorio(cnpj, "CNPJ", 18),
            ContaFrenteCaixa = Guard.TextoObrigatorio(contaFrenteCaixa, "Conta do frente de caixa", 20),
            ControleLimpeza = controlaLimpeza ? "S" : "N",
            EstoqueNegativo = permiteEstoqueNegativo ? "S" : "N",
            CaixaFechado = true,
            UltimoCaixaId = "0",
        };
    }

    public bool ControlaLimpeza => string.Equals(ControleLimpeza, "S", StringComparison.OrdinalIgnoreCase);
    public bool PermiteEstoqueNegativo => string.Equals(EstoqueNegativo, "S", StringComparison.OrdinalIgnoreCase);
    public bool CaixaEstaAberto => CaixaFechado == false && !string.IsNullOrWhiteSpace(UltimoCaixaId);

    public string ExigirCaixaAberto()
    {
        if (!CaixaEstaAberto)
            throw new RegraNegocioException("Não há caixa aberto. Abra o caixa antes de continuar.");
        return UltimoCaixaId!;
    }

    public string ExigirContaFrenteCaixa() =>
        string.IsNullOrWhiteSpace(ContaFrenteCaixa)
            ? throw new RegraNegocioException("A conta do frente de caixa não está configurada nos parâmetros.")
            : ContaFrenteCaixa;

    public string ProximoCaixaId()
    {
        var atual = int.TryParse(UltimoCaixaId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numero)
            ? numero
            : 0;
        return (atual + 1).ToString(CultureInfo.InvariantCulture);
    }

    public void RegistrarAberturaCaixa(string caixaId, string? turno, DateTime abertura)
    {
        if (CaixaEstaAberto)
            throw new RegraNegocioException($"O caixa {UltimoCaixaId} já está aberto.");

        UltimoCaixaId = caixaId;
        Turno = turno;
        CaixaFechado = false;
        DataUltimaAbertura = abertura;
    }

    public void RegistrarFechamentoCaixa()
    {
        ExigirCaixaAberto();
        CaixaFechado = true;
    }

    public short? TipoPagamentoPara(FormaPagamento forma) => forma switch
    {
        FormaPagamento.Dinheiro => TipoPagamentoDinheiroId,
        FormaPagamento.CartaoDebito => TipoPagamentoDebitoId,
        FormaPagamento.CartaoCredito => TipoPagamentoCreditoId,
        FormaPagamento.Carteira => TipoPagamentoCarteiraId,
        FormaPagamento.Cortesia => TipoPagamentoCortesiaId,
        _ => null,
    };
}
