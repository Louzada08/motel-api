using Microsoft.EntityFrameworkCore;
using Motel.Core.Entities;
using Motel.Infra.Persistence;

namespace Motel.Tests.Infra;

/// <summary>Valida o modelo EF (sem banco) e confere os nomes das tabelas e colunas do legado.</summary>
public class MapeamentoEfTests
{
    private static MotelDbContext CriarContexto() => new(new DbContextOptionsBuilder<MotelDbContext>()
        .UseSqlServer("Server=localhost;Database=BDLOVEIN;Integrated Security=true;TrustServerCertificate=true")
        .Options);

    [Theory]
    [InlineData(typeof(Suite), "TB_SUITE")]
    [InlineData(typeof(OrdemServico), "TB_OS")]
    [InlineData(typeof(ItemOrdemServico), "TB_OS_ITENS")]
    [InlineData(typeof(Produto), "TB_PRODUTOS")]
    [InlineData(typeof(SessaoCaixa), "TB_CTA_CORR_SUB")]
    [InlineData(typeof(MovimentoCaixa), "TB_MOVTO_CAIXA")]
    [InlineData(typeof(ParametrosSistema), "TB_PARAMETROS")]
    [InlineData(typeof(Usuario), "TB_LOGIN_USER")]
    public void Entidades_apontam_para_as_tabelas_do_legado(Type entidade, string tabela)
    {
        using var contexto = CriarContexto();

        Assert.Equal(tabela, contexto.Model.FindEntityType(entidade)!.GetTableName());
    }

    [Fact]
    public void Colunas_smallint_do_legado_estao_mapeadas()
    {
        using var contexto = CriarContexto();
        var os = contexto.Model.FindEntityType(typeof(OrdemServico))!;

        Assert.Equal("OSV_OS_FECHADA", os.FindProperty("_fechada")!.GetColumnName());
        Assert.Equal("OSV_VAIPERNOITAR", os.FindProperty("_vaiPernoitar")!.GetColumnName());
    }

    [Fact]
    public void Coluna_de_senha_comporta_hash_pbkdf2()
    {
        using var contexto = CriarContexto();
        var senha = contexto.Model.FindEntityType(typeof(Usuario))!.FindProperty(nameof(Usuario.SenhaHash))!;

        Assert.Equal("LOGIN_USER_PASSWORD", senha.GetColumnName());
        Assert.Equal(200, senha.GetMaxLength());
    }

    [Fact]
    public void Script_do_modelo_e_gerado_sem_erros()
    {
        using var contexto = CriarContexto();

        var script = contexto.Database.GenerateCreateScript();

        Assert.Contains("CREATE TABLE [TB_OS]", script, StringComparison.Ordinal);
        Assert.Contains("[CNPJ CLIENTE] varchar(18)", script, StringComparison.Ordinal);
    }
}
