using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Enums;

namespace Motel.Tests.Core;

public class SuiteTests
{
    [Fact]
    public void Ciclo_completo_com_controle_de_limpeza()
    {
        var suite = Suite.Criar(5, 1);

        suite.Ocupar(42);
        Assert.Equal(StatusSuite.Ocupada, suite.Status);
        Assert.Equal(42, suite.OrdemServicoAtualId);

        suite.SolicitarSaida();
        Assert.Equal(StatusSuite.AguardandoVistoria, suite.Status);

        suite.ConcluirAtendimento(controlaLimpeza: true);
        Assert.Equal(StatusSuite.AguardandoLimpeza, suite.Status);
        Assert.True(suite.PossuiOrdemServico);

        suite.IniciarLimpeza();
        Assert.Equal(StatusSuite.Limpando, suite.Status);

        suite.Liberar();
        Assert.Equal(StatusSuite.Livre, suite.Status);
        Assert.False(suite.PossuiOrdemServico);
    }

    [Fact]
    public void Sem_controle_de_limpeza_fica_livre_apos_o_pagamento()
    {
        var suite = Fabricas.SuiteOcupada();

        suite.ConcluirAtendimento(controlaLimpeza: false);

        Assert.Equal(StatusSuite.Livre, suite.Status);
        Assert.Equal(0, suite.OrdemServicoAtualId);
    }

    [Fact]
    public void Reabrir_volta_para_ocupada()
    {
        var suite = Fabricas.SuiteOcupada();
        suite.SolicitarSaida();

        suite.Reabrir();

        Assert.Equal(StatusSuite.Ocupada, suite.Status);
    }

    [Fact]
    public void Nao_ocupa_suite_que_nao_esta_livre()
    {
        var suite = Fabricas.SuiteOcupada();

        Assert.Throws<RegraNegocioException>(() => suite.Ocupar(200));
    }

    [Fact]
    public void Nao_inicia_limpeza_de_suite_ocupada()
    {
        var suite = Fabricas.SuiteOcupada();

        Assert.Throws<RegraNegocioException>(suite.IniciarLimpeza);
    }

    [Fact]
    public void Manutencao_somente_a_partir_de_livre()
    {
        var suite = Suite.Criar(3, 1);

        suite.ColocarEmManutencao();
        Assert.Equal(StatusSuite.EmManutencao, suite.Status);
        Assert.Throws<RegraNegocioException>(() => suite.Ocupar(1));

        suite.RetirarDaManutencao();
        Assert.True(suite.EstaLivre);
    }
}
