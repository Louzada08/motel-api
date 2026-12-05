using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motel.Core.Entities;

namespace Motel.Infra.Persistence.Configurations;

internal sealed class SuiteConfiguration : IEntityTypeConfiguration<Suite>
{
    public void Configure(EntityTypeBuilder<Suite> builder)
    {
        builder.ToTable("TB_SUITE");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("TST_SUITE_ID").ValueGeneratedNever();
        builder.Property(s => s.Caracteristica).HasColumnName("TST_CARACTERISTICA").HasMaxLength(10);
        builder.Property(s => s.OrdemServicoAtualId).HasColumnName("TST_OS");
        builder.Property(s => s.Status).HasColumnName("TST_STATUS").HasMaxLength(2)
            .HasConversion(Conversores.StatusSuite).IsRequired();
        builder.Property(s => s.SuiteTransferidaId).HasColumnName("TST_SUITE_TRANSF_ID");
        builder.Property(s => s.Celula).HasColumnName("TST_CELULA").HasMaxLength(2);
        builder.Property(s => s.CategoriaId).HasColumnName("TST_CATEGORIA_ID");
        builder.Ignore(s => s.PossuiOrdemServico);
        builder.Ignore(s => s.EstaLivre);

        builder.HasOne(s => s.Categoria).WithMany().HasForeignKey(s => s.CategoriaId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class OrdemServicoConfiguration : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> builder)
    {
        builder.ToTable("TB_OS");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("OSV_NUMERO_ID").UseIdentityColumn();
        builder.Property(o => o.SuiteId).HasColumnName("OSV_SUITE_ID");
        builder.Property(o => o.Entrada).HasColumnName("OSV_DTHS_ENTRADA");
        builder.Property(o => o.Saida).HasColumnName("OSV_DTHS_SAIDA");
        builder.Property(o => o.TotalUso).HasColumnName("OSV_TOTAL_USO").HasPrecision(7, 2);
        builder.Property(o => o.TotalConsumo).HasColumnName("OSV_TOTAL_CONSUMO").HasPrecision(7, 2);
        builder.Property(o => o.Desconto).HasColumnName("OSV_DESCONTO").HasPrecision(6, 2);
        builder.Property(o => o.Acrescimo).HasColumnName("OSV_ACRESCIMO").HasPrecision(6, 2);
        builder.Property(o => o.TotalPago).HasColumnName("OSV_TOTAL_PAGO").HasPrecision(8, 2);
        builder.Property(o => o.Troco).HasColumnName("OSV_TROCO").HasPrecision(7, 2);
        builder.Property(o => o.Deposito).HasColumnName("OSV_DEPOSITO").HasPrecision(7, 2);
        builder.Property(o => o.Ocorrencia).HasColumnName("OSV_OCORRENCIA").HasMaxLength(200);
        builder.Property(o => o.ValorIncidente).HasColumnName("OSV_VLRINCIDENTE").HasPrecision(8, 2);
        builder.Property<short?>("_fechada").HasColumnName("OSV_OS_FECHADA");
        builder.Property<short?>("_vaiPernoitar").HasColumnName("OSV_VAIPERNOITAR");
        builder.Property(o => o.Cliente).HasColumnName("OSV_CLIENTE").HasMaxLength(30);
        builder.Property(o => o.DescricaoTabelaPreco).HasColumnName("OSV_DESCTABPRECO2").HasMaxLength(40);
        builder.Property(o => o.UsuarioVistoriaId).HasColumnName("OSV_USR_VISTORIA");
        builder.Property(o => o.UsuarioLimpezaId).HasColumnName("OSV_USR_LIMPEZA");
        builder.Property(o => o.InicioLimpeza).HasColumnName("OSV_HSINI_LIMPEZA");
        builder.Property(o => o.FimLimpeza).HasColumnName("OSV_HSFIN_LIMPEZA");
        builder.Property(o => o.Placa).HasColumnName("OSV_PLACA").HasMaxLength(8);
        builder.Property(o => o.Veiculo).HasColumnName("OSV_VEICULO").HasMaxLength(15);
        builder.Property(o => o.Dinheiro).HasColumnName("OSV_DINHEIRO").HasPrecision(8, 2);
        builder.Property(o => o.CartaoDebito).HasColumnName("OSV_CDEBITO").HasPrecision(8, 2);
        builder.Property(o => o.CartaoCredito).HasColumnName("OSV_CCREDITO").HasPrecision(8, 2);
        builder.Property(o => o.Cortesia).HasColumnName("OSV_CORTESIA").HasPrecision(8, 2);
        builder.Property(o => o.Carteira).HasColumnName("OSV_CARTEIRA").HasPrecision(8, 2);
        builder.Property(o => o.Turno).HasColumnName("OSV_TURNO").HasMaxLength(2);
        builder.Property(o => o.CaixaId).HasColumnName("OSV_CAIXANR").HasMaxLength(5);
        builder.Property(o => o.UsuarioId).HasColumnName("OSV_USUARIO");
        builder.Ignore(o => o.Fechada);
        builder.Ignore(o => o.VaiPernoitar);
        builder.Ignore(o => o.Subtotal);

        builder.HasMany(o => o.Itens).WithOne().HasForeignKey(i => i.OrdemServicoId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(o => o.Itens).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class ItemOrdemServicoConfiguration : IEntityTypeConfiguration<ItemOrdemServico>
{
    public void Configure(EntityTypeBuilder<ItemOrdemServico> builder)
    {
        builder.ToTable("TB_OS_ITENS");
        builder.HasKey(i => new { i.OrdemServicoId, i.ProdutoId });
        builder.Property(i => i.OrdemServicoId).HasColumnName("IOS_NUMERO_ID");
        builder.Property(i => i.ProdutoId).HasColumnName("IOS_CODPRODUTO");
        builder.Property(i => i.Quantidade).HasColumnName("IOS_QTD");
        builder.Property(i => i.QuantidadePendente).HasColumnName("IOS_QTD_PENDENTE");
        builder.Property(i => i.ValorUnitario).HasColumnName("IOS_VALOR").HasPrecision(6, 2);
        builder.Property(i => i.Frigobar).HasColumnName("IOS_FRIGOBAR");
        builder.Property(i => i.Cancelado).HasColumnName("IOS_CANCELADO");
        builder.Ignore(i => i.Total);

        builder.HasOne<Produto>().WithMany().HasForeignKey(i => i.ProdutoId).OnDelete(DeleteBehavior.Restrict);
    }
}
