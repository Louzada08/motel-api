using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Motel.Core.Entities;

namespace Motel.Infra.Persistence.Configurations;

internal sealed class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("TB_CATEGORIA");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("CAT_ID").UseIdentityColumn();
        builder.Property(c => c.Nome).HasColumnName("CAT_NOME").HasMaxLength(Categoria.TamanhoNome).IsRequired();
        builder.Property(c => c.Abreviatura).HasColumnName("CAT_ABREVIATURA").HasMaxLength(Categoria.TamanhoAbreviatura).IsRequired();
    }
}

internal sealed class GrupoProdutoConfiguration : IEntityTypeConfiguration<GrupoProduto>
{
    public void Configure(EntityTypeBuilder<GrupoProduto> builder)
    {
        builder.ToTable("TB_GRUPOS");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).HasColumnName("GRU_GRUPO_ID").UseIdentityColumn();
        builder.Property(g => g.Nome).HasColumnName("GRU_NOME").HasMaxLength(25).IsRequired();
        builder.Property(g => g.Observacao).HasColumnName("GRU_OBSERVACAO").HasColumnType("text");
    }
}

internal sealed class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("TB_PRODUTOS");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("PRO_CODIGO_ID").UseIdentityColumn();
        builder.Property(p => p.Descricao).HasColumnName("PRO_DESCRICAO").HasMaxLength(Produto.TamanhoDescricao).IsRequired();
        builder.Property(p => p.DescricaoCardapio).HasColumnName("PRO_DESC_CARDAPIO").HasMaxLength(Produto.TamanhoDescricaoCardapio);
        builder.Property(p => p.QuantidadeAlmoxarifado).HasColumnName("PRO_QTD_ALMOXARIF");
        builder.Property(p => p.QuantidadeRecepcao).HasColumnName("PRO_QTD_RECEP");
        builder.Property(p => p.QuantidadeMinima).HasColumnName("PRO_QTD_MIN");
        builder.Property(p => p.ValorCusto).HasColumnName("PRO_VLR_CUSTO").HasPrecision(6, 2);
        builder.Property(p => p.Valor).HasColumnName("PRO_VALOR").HasPrecision(8, 2);
        builder.Property(p => p.GrupoId).HasColumnName("PRO_GRUPO_ID");
        builder.Property(p => p.Tipo).HasColumnName("PRO_TIPO").HasMaxLength(1).IsRequired();
        builder.Property(p => p.ExibeNoCardapio).HasColumnName("PRO_CARDAPIO").HasMaxLength(1)
            .HasConversion(Conversores.SimNao).IsRequired();
        builder.Property(p => p.Inativo).HasColumnName("PRO_INATIVO");
        builder.Ignore(p => p.EstoqueAbaixoDoMinimo);

        builder.HasOne<GrupoProduto>().WithMany().HasForeignKey(p => p.GrupoId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class GrupoUsuarioConfiguration : IEntityTypeConfiguration<GrupoUsuario>
{
    public void Configure(EntityTypeBuilder<GrupoUsuario> builder)
    {
        builder.ToTable("TB_LOGIN_GROUP");
        builder.HasKey(g => g.Nome);
        builder.Property(g => g.Nome).HasColumnName("LOGIN_GROUP_NAME").HasMaxLength(60);
        builder.Property(g => g.Administrador).HasColumnName("LOGIN_GROUP_IS_ADMIN");
        builder.Property(g => g.Atendente).HasColumnName("LOGIN_GROUP_IS_ATTENDANT");
    }
}

internal sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("TB_LOGIN_USER");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("LOGIN_USER_ID").UseIdentityColumn();
        builder.Property(u => u.NomeGrupo).HasColumnName("LOGIN_GROUP_NAME").HasMaxLength(60).IsRequired();
        builder.Property(u => u.Login).HasColumnName("LOGIN_USER_LOGIN").HasMaxLength(40).IsRequired();
        // varchar(200) após database/scripts/001_aumentar_coluna_senha.sql (era varchar(40) no legado).
        builder.Property(u => u.SenhaHash).HasColumnName("LOGIN_USER_PASSWORD").HasMaxLength(200).IsRequired();
        builder.Property(u => u.Nome).HasColumnName("LOGIN_USER_NAME").HasMaxLength(60).IsRequired();
        builder.Property(u => u.Email).HasColumnName("LOGIN_USER_EMAIL").HasMaxLength(60);
        builder.Property(u => u.Turno).HasColumnName("LOGIN_USER_TURNO").HasMaxLength(2);
        builder.HasIndex(u => u.Login).IsUnique();

        builder.HasOne(u => u.Grupo).WithMany().HasForeignKey(u => u.NomeGrupo);
    }
}
