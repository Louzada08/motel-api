using Microsoft.Extensions.Options;
using Motel.Application.Autenticacao;
using Motel.Infra.Repositories;
using Motel.Infra.Seguranca;

namespace Motel.Tests.Infra;

public class SegurancaTests
{
    private static SenhaHasher Hasher(bool migrar = false)
        => new(Options.Create(new SegurancaOptions { MigrarSenhasLegadas = migrar, IteracoesPbkdf2 = 100_000 }));

    [Theory]
    [InlineData("a")]
    [InlineData("ab")]
    [InlineData("123")]
    [InlineData("senha123")]
    [InlineData("Motel@2026!")]
    [InlineData("ação-çãé")]
    [InlineData("uma senha bem maior que quarenta caracteres para testar")]
    public void Porte_gera_o_mesmo_resultado_do_algoritmo_legado(string senha)
    {
        Assert.Equal(AlgoritmoLegadoReferencia.Encripta(senha), SenhaLegada.Criptografar(senha));
    }

    [Fact]
    public void Senha_legada_correta_e_aceita_e_marcada_para_atualizar()
    {
        var armazenada = AlgoritmoLegadoReferencia.Encripta("1234");

        Assert.Equal(ResultadoVerificacaoSenha.ValidaPrecisaAtualizar, Hasher().Verificar("1234", armazenada));
        Assert.Equal(ResultadoVerificacaoSenha.Invalida, Hasher().Verificar("4321", armazenada));
    }

    [Fact]
    public void Sem_migracao_habilitada_nao_gera_hash_novo()
    {
        Assert.Null(Hasher(migrar: false).GerarHashAtualizado("1234"));
    }

    [Fact]
    public void Hash_pbkdf2_confere_a_senha()
    {
        var hasher = Hasher(migrar: true);
        var hash = hasher.GerarHashAtualizado("S3nh@Forte")!;

        Assert.StartsWith("PBKDF2$", hash);
        Assert.Equal(ResultadoVerificacaoSenha.Valida, hasher.Verificar("S3nh@Forte", hash));
        Assert.Equal(ResultadoVerificacaoSenha.Invalida, hasher.Verificar("errada", hash));
    }

    [Theory]
    [InlineData(DayOfWeek.Sunday, 7, 1)]
    [InlineData(DayOfWeek.Saturday, 7, 7)]
    [InlineData(DayOfWeek.Monday, 1, 1)]
    [InlineData(DayOfWeek.Sunday, 1, 7)]
    public void Dia_da_semana_segue_o_datefirst_do_sql_server(DayOfWeek dia, int dateFirst, int esperado)
    {
        Assert.Equal(esperado, TabelaPrecoRepository.DiaDaSemanaSql(dia, dateFirst));
    }
}
