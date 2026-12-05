using Motel.Core.Common;
using Motel.Core.Enums;
using Motel.Core.Pricing;

namespace Motel.Tests.Core;

public class CalculadoraPermanenciaTests
{
    private static readonly DateTime Entrada = new(2026, 12, 5, 14, 0, 0);
    private readonly CalculadoraPermanencia _calculadora = new();

    /// <summary>Período livre: 2h por R$ 50, adicional de R$ 10 a cada 60 min, até 6h; tolerância 0h15.</summary>
    private static FaixaPreco FaixaNormal(bool periodoFixo = false) => new()
    {
        NomeRegra = "NORMAL",
        PeriodoFixo = periodoFixo,
        Tolerancia = TimeSpan.FromMinutes(15),
        ValorPernoite = 0,
        ValorDiaria = 0,
        PeriodoMinimo = TimeSpan.FromHours(6),
        HoraInicial = TimeSpan.FromHours(6),
        HoraFinal = TimeSpan.FromHours(18),
        Permanencia = TimeSpan.FromHours(2),
        ValorPermanencia = 50m,
        IntervaloAdicional = TimeSpan.FromMinutes(60),
        ValorAdicional = 10m,
    };

    private static FaixaPreco FaixaLonga() => FaixaNormal() with
    {
        NomeRegra = "LONGA",
        Permanencia = TimeSpan.FromHours(12),
        ValorPermanencia = 120m,
        PeriodoMinimo = TimeSpan.FromHours(12),
    };

    private decimal Calcular(TimeSpan permanencia, params FaixaPreco[] faixas)
        => _calculadora.Calcular(faixas, Entrada, Entrada + permanencia, TipoPeriodo.Permanencia).Valor;

    [Theory]
    [InlineData(10, 50)]   // dentro da tolerância
    [InlineData(90, 50)]   // dentro da permanência
    [InlineData(150, 60)]  // 2h30: 1 adicional
    [InlineData(195, 60)]  // 3h15: minutos iguais aos da tolerância, não soma +1
    [InlineData(210, 70)]  // 3h30: 2 adicionais
    public void Periodo_livre_cobra_permanencia_e_adicionais(int minutos, decimal esperado)
    {
        Assert.Equal(esperado, Calcular(TimeSpan.FromMinutes(minutos), FaixaNormal()));
    }

    [Fact]
    public void Regra_herdada_do_legado_soma_um_adicional_quando_os_minutos_diferem_da_tolerancia()
    {
        // 4h00: excedente de 2h = 2 adicionais, +1 porque 0 min ≠ 15 min da tolerância. Comportamento do legado.
        Assert.Equal(80m, Calcular(TimeSpan.FromHours(4), FaixaNormal()));
    }

    [Fact]
    public void Passando_do_periodo_minimo_usa_a_proxima_faixa()
    {
        Assert.Equal(120m, Calcular(TimeSpan.FromHours(7), FaixaNormal(), FaixaLonga()));
    }

    [Fact]
    public void Diaria_cobra_por_dia_iniciado()
    {
        var resultado = _calculadora.Calcular([FaixaNormal()], Entrada, Entrada.AddHours(26), TipoPeriodo.Diaria);

        Assert.Equal(100m, resultado.Valor);
    }

    [Fact]
    public void Periodo_fixo_so_vale_com_saida_dentro_do_horario_da_faixa()
    {
        var faixa = FaixaNormal(periodoFixo: true);

        Assert.Equal(60m, Calcular(TimeSpan.FromMinutes(150), faixa));   // saída 16:30
        Assert.Equal(0m, Calcular(TimeSpan.FromHours(5), faixa));        // saída 19:00, fora da faixa
    }

    [Fact]
    public void Sem_tabela_de_preco_o_valor_e_zero()
    {
        var resultado = _calculadora.Calcular([], Entrada, Entrada.AddHours(1), TipoPeriodo.Permanencia);

        Assert.Equal(0m, resultado.Valor);
        Assert.Equal(TimeSpan.FromHours(1), resultado.Tempo);
    }

    [Fact]
    public void Saida_antes_da_entrada_e_recusada()
    {
        Assert.Throws<RegraNegocioException>(() =>
            _calculadora.Calcular([FaixaNormal()], Entrada, Entrada.AddMinutes(-5), TipoPeriodo.Permanencia));
    }

    [Fact]
    public void Descricao_informa_a_regra_aplicada()
    {
        var resultado = _calculadora.Calcular([FaixaNormal()], Entrada, Entrada.AddHours(1), TipoPeriodo.Permanencia);

        Assert.StartsWith("NORMAL", resultado.Descricao);
    }

    [Fact]
    public void Promocao_substitui_os_valores_quando_tem_horas()
    {
        var (permanencia, valor, _, _) = FaixaPreco.ResolverPromocao(
            TimeSpan.FromHours(2), 50m, TimeSpan.FromHours(1), 10m,
            TimeSpan.FromHours(3), 40m, TimeSpan.FromHours(1), 8m);

        Assert.Equal(TimeSpan.FromHours(3), permanencia);
        Assert.Equal(40m, valor);
    }
}
