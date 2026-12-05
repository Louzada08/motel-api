using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motel.Infra.Persistence.Modelos;

namespace Motel.Infra.Persistence.Configurations;

internal sealed class PeriodoModeloConfiguration : IEntityTypeConfiguration<PeriodoModelo>
{
    public void Configure(EntityTypeBuilder<PeriodoModelo> builder)
    {
        builder.ToTable("TB_PERIODO");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("PER_ID").UseIdentityColumn();
        builder.Property(p => p.CategoriaId).HasColumnName("PER_CATEGORIA_ID");
        builder.Property(p => p.DiaSemanaInicial).HasColumnName("PER_DIA_SEMANA_INI");
        builder.Property(p => p.DiaSemanaFinal).HasColumnName("PER_DIA_SEMANA_FIN");
        builder.Property(p => p.HoraInicial).HasColumnName("PER_HORAS_INI");
        builder.Property(p => p.HoraFinal).HasColumnName("PER_HORAS_FIN");
        builder.Property(p => p.TipoPeriodo).HasColumnName("PER_TIPO_PERIODO");
        builder.Property(p => p.PeriodoFixo).HasColumnName("PER_TIPO_PERNOITE");
        builder.Property(p => p.Tolerancia).HasColumnName("PER_HSTOLERANCIA");
        builder.Property(p => p.ValorPernoite).HasColumnName("PER_VALOR_PERNOITE").HasPrecision(8, 2);
        builder.Property(p => p.ValorDiaria).HasColumnName("PER_VALOR_DIARIA").HasPrecision(8, 2);
        builder.Property(p => p.NomeRegra).HasColumnName("PER_NOME_REGRA").HasMaxLength(10);
    }
}

internal sealed class PrecoModeloConfiguration : IEntityTypeConfiguration<PrecoModelo>
{
    public void Configure(EntityTypeBuilder<PrecoModelo> builder)
    {
        builder.ToTable("TB_PRECO");
        builder.HasKey(p => new { p.PeriodoId, p.Id });
        builder.Property(p => p.Id).HasColumnName("PRE_ID").ValueGeneratedNever();
        builder.Property(p => p.PeriodoId).HasColumnName("PRE_PERIODO_ID");
        builder.Property(p => p.HoraInicial).HasColumnName("PRE_HORAS_INI");
        builder.Property(p => p.HoraFinal).HasColumnName("PRE_HORAS_FIN");
        builder.Property(p => p.PeriodoMinimo).HasColumnName("PRE_PERIODO_MINIMO").HasMaxLength(11);
        builder.Property(p => p.Permanencia).HasColumnName("PRE_QTDHORAS_PERIODO");
        builder.Property(p => p.ValorPermanencia).HasColumnName("PRE_VALOR_PERIODO").HasPrecision(8, 2);
        builder.Property(p => p.IntervaloAdicional).HasColumnName("PRE_QTDHORAS_ADICIONAL");
        builder.Property(p => p.ValorAdicional).HasColumnName("PRE_VALOR_ADICIONAL").HasPrecision(8, 2);
        builder.Property(p => p.PermanenciaPromocao).HasColumnName("FD_QTDHS_PER_PROMOCAO");
        builder.Property(p => p.ValorPermanenciaPromocao).HasColumnName("FD_VALOR_PER_PROMOCAO").HasPrecision(8, 2);
        builder.Property(p => p.IntervaloAdicionalPromocao).HasColumnName("FD_QTDHS_ADICIONAL_PROMOCAO");
        builder.Property(p => p.ValorAdicionalPromocao).HasColumnName("FD_VALOR_ADICIONAL_PROMOCAO").HasPrecision(8, 2);

        builder.HasOne<PeriodoModelo>().WithMany().HasForeignKey(p => p.PeriodoId);
    }
}
