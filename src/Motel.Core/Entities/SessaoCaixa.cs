using Motel.Core.Common;

namespace Motel.Core.Entities;

/// <summary>
/// Abertura de caixa / turno (TB_CTA_CORR_SUB). O número do caixa é sequencial e
/// fica guardado em <see cref="ParametrosSistema.UltimoCaixaId"/>.
/// </summary>
public sealed class SessaoCaixa
{
    public string Id { get; private set; } = string.Empty;
    public string ContaId { get; private set; } = string.Empty;
    public short? QuantidadeOsFechadas { get; private set; }
    public short? QuantidadeVendaDireta { get; private set; }
    public short? QuantidadeOsAbertas { get; private set; }
    public short? QuantidadeOsCanceladasTolerancia { get; private set; }
    public short? QuantidadeSuitesTransferidas { get; private set; }
    public DateTime? Abertura { get; private set; }
    public long UsuarioAberturaId { get; private set; }
    public DateTime? Fechamento { get; private set; }
    public long UsuarioFechamentoId { get; private set; }
    public string? Turno { get; private set; }
    public decimal Cortesia { get; private set; }

    private SessaoCaixa() { }

    public bool EstaAberta => Fechamento is null;

    public static SessaoCaixa Abrir(string id, string contaId, long usuarioId, string? turno, DateTime abertura)
    {
        return new SessaoCaixa
        {
            Id = Guard.TextoObrigatorio(id, "Número do caixa", 5),
            ContaId = Guard.TextoObrigatorio(contaId, "Conta do frente de caixa", 20),
            UsuarioAberturaId = usuarioId,
            Turno = Guard.TextoOpcional(turno, "Turno", 2),
            Abertura = abertura,
            QuantidadeOsAbertas = 0,
            QuantidadeOsFechadas = 0,
            QuantidadeVendaDireta = 0,
            QuantidadeOsCanceladasTolerancia = 0,
            QuantidadeSuitesTransferidas = 0,
        };
    }

    public void Fechar(long usuarioId, DateTime fechamento)
    {
        ExigirAberta();
        UsuarioFechamentoId = usuarioId;
        Fechamento = fechamento;
    }

    public void RegistrarOsAberta()
    {
        ExigirAberta();
        QuantidadeOsAbertas = (short)((QuantidadeOsAbertas ?? 0) + 1);
    }

    public void RegistrarOsFechada()
    {
        ExigirAberta();
        QuantidadeOsFechadas = (short)((QuantidadeOsFechadas ?? 0) + 1);
    }

    public void ExigirAberta()
    {
        if (!EstaAberta)
            throw new RegraNegocioException($"O caixa {Id} está fechado.");
    }
}
