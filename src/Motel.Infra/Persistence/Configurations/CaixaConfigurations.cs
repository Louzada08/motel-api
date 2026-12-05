using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motel.Core.Entities;

namespace Motel.Infra.Persistence.Configurations;

internal sealed class SessaoCaixaConfiguration : IEntityTypeConfiguration<SessaoCaixa>
{
    public void Configure(EntityTypeBuilder<SessaoCaixa> builder)
    {
        builder.ToTable("TB_CTA_CORR_SUB");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("FD_SUBCTA_ID").HasMaxLength(5).ValueGeneratedNever();
        builder.Property(c => c.ContaId).HasColumnName("TCC_CONTA_ID").HasMaxLength(20).IsRequired();
        builder.Property(c => c.QuantidadeOsFechadas).HasColumnName("FD_QTD_OS_FECHADAS");
        builder.Property(c => c.QuantidadeVendaDireta).HasColumnName("FD_QTD_VENDA_DIRETA");
        builder.Property(c => c.QuantidadeOsAbertas).HasColumnName("FD_QTD_OS_ABERTAS");
        builder.Property(c => c.QuantidadeOsCanceladasTolerancia).HasColumnName("FD_QTD_OS_CANC_TOLERANCIA");
        builder.Property(c => c.QuantidadeSuitesTransferidas).HasColumnName("FD_QTD_SUITES_TRANSFERIDAS");
        builder.Property(c => c.Abertura).HasColumnName("FD_DATAHORA_ABERTURA");
        builder.Property(c => c.UsuarioAberturaId).HasColumnName("FD_USR_ABERTURA");
        builder.Property(c => c.Fechamento).HasColumnName("FD_DATAHORA_FECHAMENTO");
        builder.Property(c => c.UsuarioFechamentoId).HasColumnName("FD_USR_FECHAMENTO");
        builder.Property(c => c.Turno).HasColumnName("FD_TURNO").HasMaxLength(2);
        builder.Property(c => c.Cortesia).HasColumnName("FD_CORTESIA").HasPrecision(8, 2);
        builder.Ignore(c => c.EstaAberta);
    }
}

internal sealed class MovimentoCaixaConfiguration : IEntityTypeConfiguration<MovimentoCaixa>
{
    public void Configure(EntityTypeBuilder<MovimentoCaixa> builder)
    {
        builder.ToTable("TB_MOVTO_CAIXA");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("TMC_LANCAMENTO_ID").UseIdentityColumn();
        builder.Property(m => m.DataMovimento).HasColumnName("TFC_DATA_MOVTO");
        builder.Property(m => m.Historico).HasColumnName("TFC_HISTORICO").HasMaxLength(90);
        builder.Property(m => m.Natureza).HasColumnName("TFC_DC").HasMaxLength(1)
            .HasConversion(Conversores.Natureza).IsRequired();
        builder.Property(m => m.Valor).HasColumnName("TFC_VALOR").HasPrecision(8, 2);
        builder.Property(m => m.UsuarioId).HasColumnName("LOGIN_USER_ID");
        builder.Property(m => m.ContaId).HasColumnName("TCC_CONTA_ID").HasMaxLength(20).IsRequired();
        builder.Property(m => m.CaixaId).HasColumnName("FD_SUBCTA_ID").HasMaxLength(5);
        builder.Property(m => m.Turno).HasColumnName("FD_TURNO").HasMaxLength(2);
        builder.Property(m => m.PlanoContaCodigo).HasColumnName("PL_CODIGO").HasMaxLength(6);
        builder.Property(m => m.TipoPagamentoId).HasColumnName("FD_TIPOPAGTO_ID");
        builder.Property(m => m.PessoaId).HasColumnName("FD_PESSOA_ID");
        builder.Property(m => m.CentroCustoId).HasColumnName("FD_CCUSTO_ID");
        builder.Property(m => m.ComandaId).HasColumnName("FD_COMANDA_ID");
        builder.Property(m => m.Pago).HasColumnName("TFC_PAGO");
        builder.Property(m => m.DataBaixa).HasColumnName("TFC_DATA_BAIXA");
        builder.Property(m => m.DataVencimento).HasColumnName("TFC_DATA_VECTO");
        builder.Property(m => m.DataHoraMovimento).HasColumnName("TFC_DATAHORA_MOVTO");
        builder.Property(m => m.ValorBaixa).HasColumnName("TFC_VALOR_BAIXA").HasPrecision(8, 2);
        builder.Ignore(m => m.ValorComSinal);
        builder.HasIndex(m => new { m.CaixaId, m.ContaId });
    }
}

internal sealed class ParametrosSistemaConfiguration : IEntityTypeConfiguration<ParametrosSistema>
{
    public void Configure(EntityTypeBuilder<ParametrosSistema> builder)
    {
        builder.ToTable("TB_PARAMETROS");
        builder.HasKey(p => p.Cnpj);
        builder.Property(p => p.Cnpj).HasColumnName("CNPJ CLIENTE").HasMaxLength(18).ValueGeneratedNever();
        builder.Property(p => p.RazaoSocial).HasColumnName("RAZAO SOCIAL CLIENTE").HasMaxLength(60);
        builder.Property(p => p.NomeFantasia).HasColumnName("NOME FANTASIA CLIENTE").HasMaxLength(60);
        builder.Property(p => p.ContaFrenteCaixa).HasColumnName("PAR_CONTA_FRENTE_DE_CAIXA").HasMaxLength(20);
        builder.Property(p => p.UltimoCaixaId).HasColumnName("PAR_ULTIMOCAIXA_ID").HasMaxLength(5);
        builder.Property(p => p.Turno).HasColumnName("PAR_TURNO").HasMaxLength(2);
        builder.Property(p => p.CaixaFechado).HasColumnName("PAR_CAIXA_FECHADO");
        builder.Property(p => p.DataUltimaAbertura).HasColumnName("PAR_DATA_ULT_ABERTURA");
        builder.Property(p => p.TipoPagamentoDinheiroId).HasColumnName("PAR_OS_DINH");
        builder.Property(p => p.TipoPagamentoDebitoId).HasColumnName("PAR_OS_CDEB");
        builder.Property(p => p.TipoPagamentoCreditoId).HasColumnName("PAR_OS_CCRE");
        builder.Property(p => p.TipoPagamentoCarteiraId).HasColumnName("PAR_OS_CREC");
        builder.Property(p => p.TipoPagamentoCortesiaId).HasColumnName("PAR_OS_CORTESIA");
        builder.Property(p => p.TipoPagamentoCaixaInicialId).HasColumnName("PAR_CXINICIO");
        builder.Property(p => p.ClientePadraoId).HasColumnName("PAR_IDCLIENTE");
        builder.Property(p => p.CentroCustoVendaId).HasColumnName("PAR_CC_VENDA");
        builder.Property(p => p.CentroCustoDespesaId).HasColumnName("PAR_CC_DESPESA");
        builder.Property(p => p.PlanoContaVendaServicos).HasColumnName("PAR_PLVENDASERVICOS").HasMaxLength(6);
        builder.Property(p => p.PlanoContaCaixaInicial).HasColumnName("PAR_PLCAIXAINICIAL").HasMaxLength(6);
        builder.Property(p => p.PlanoContaSangria).HasColumnName("PAR_PLSANGRIACAIXA").HasMaxLength(6);
        builder.Property(p => p.PlanoContaReforco).HasColumnName("PAR_PLREFORCOCAIXA").HasMaxLength(6);
        builder.Property(p => p.ControleLimpeza).HasColumnName("PAR_CTRL_LIMPEZA").HasMaxLength(1).IsRequired();
        builder.Property(p => p.EstoqueNegativo).HasColumnName("PAR_ESTNEGATIVO").HasMaxLength(1);
        builder.Ignore(p => p.ControlaLimpeza);
        builder.Ignore(p => p.PermiteEstoqueNegativo);
        builder.Ignore(p => p.CaixaEstaAberto);
    }
}
