using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Infra.Persistence.Modelos;

namespace Motel.Infra.Persistence;

/// <summary>
/// Contexto mapeado para o banco legado (BDLOVEIN). O schema não é criado nem alterado
/// pelo EF: os nomes de tabelas e colunas são os originais.
/// </summary>
public sealed class MotelDbContext(DbContextOptions<MotelDbContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<GrupoProduto> GruposProduto => Set<GrupoProduto>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Suite> Suites => Set<Suite>();
    public DbSet<OrdemServico> OrdensServico => Set<OrdemServico>();
    public DbSet<SessaoCaixa> SessoesCaixa => Set<SessaoCaixa>();
    public DbSet<MovimentoCaixa> MovimentosCaixa => Set<MovimentoCaixa>();
    public DbSet<ParametrosSistema> Parametros => Set<ParametrosSistema>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<PeriodoModelo> Periodos => Set<PeriodoModelo>();
    public DbSet<PrecoModelo> Precos => Set<PrecoModelo>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);
        // O banco legado usa varchar e datetime; mapear igual evita conversões implícitas nos índices.
        configurationBuilder.Properties<string>().AreUnicode(false);
        configurationBuilder.Properties<DateTime>().HaveColumnType("datetime");
        configurationBuilder.Properties<DateOnly>().HaveColumnType("date");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MotelDbContext).Assembly);
    }
}
