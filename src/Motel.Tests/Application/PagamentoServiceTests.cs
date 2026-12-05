using Microsoft.Extensions.Time.Testing;
using Motel.Application.Common;
using Motel.Application.OrdensServico;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Enums;
using Motel.Core.Interfaces;
using Motel.Core.Pricing;
using NSubstitute;

namespace Motel.Tests.Application;

public class PagamentoServiceTests
{
    private readonly IOrdemServicoRepository _ordens = Substitute.For<IOrdemServicoRepository>();
    private readonly ISuiteRepository _suites = Substitute.For<ISuiteRepository>();
    private readonly ICaixaRepository _caixas = Substitute.For<ICaixaRepository>();
    private readonly IParametrosRepository _parametros = Substitute.For<IParametrosRepository>();
    private readonly IValorUsoService _valorUso = Substitute.For<IValorUsoService>();
    private readonly IUsuarioAtual _usuario = Substitute.For<IUsuarioAtual>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly FakeTimeProvider _relogio = new(new DateTimeOffset(Fabricas.Entrada.AddHours(2)));
    private readonly List<MovimentoCaixa> _lancamentos = [];

    private readonly OrdemServico _os = Fabricas.OrdemAberta();
    private readonly Suite _suite = Fabricas.SuiteOcupada();
    private SessaoCaixa _caixa = null!;

    private PagamentoService CriarServico(bool controlaLimpeza = true, bool abrirCaixa = true)
    {
        var parametros = ParametrosSistema.Criar("00.000.000/0001-00", "FRENTE", controlaLimpeza);
        if (abrirCaixa)
            parametros.RegistrarAberturaCaixa("1", "01", Fabricas.Entrada);
        _caixa = SessaoCaixa.Abrir("1", "FRENTE", 1, "01", Fabricas.Entrada);

        _parametros.ObterAsync(Arg.Any<CancellationToken>()).Returns(parametros);
        _caixas.ObterAsync("1", Arg.Any<CancellationToken>()).Returns(_caixa);
        _caixas.AdicionarMovimento(Arg.Do<MovimentoCaixa>(_lancamentos.Add));
        _ordens.ObterAsync(100, Arg.Any<CancellationToken>()).Returns(_os);
        _suites.ObterAsync(1, Arg.Any<CancellationToken>()).Returns(_suite);
        _valorUso.CalcularAsync(_os, Arg.Any<DateTime>(), Arg.Any<TipoPeriodo?>(), Arg.Any<CancellationToken>())
            .Returns(new ResultadoPermanencia(50m, TimeSpan.FromHours(2), "NORMAL"));
        _usuario.Id.Returns(9);

        return new PagamentoService(_ordens, _suites, _caixas, _parametros, _valorUso, _usuario, _relogio, _uow);
    }

    private static PagamentoRequest Pagamento(decimal dinheiro = 0, decimal debito = 0)
        => new(dinheiro, debito, 0, 0, 0, 0, 0, null);

    [Fact]
    public async Task Recebe_calcula_o_uso_fecha_a_os_e_lanca_uma_entrada_por_forma()
    {
        var servico = CriarServico();

        var resultado = await servico.ReceberAsync(100, Pagamento(dinheiro: 30m, debito: 30m));

        Assert.True(_os.Fechada);
        Assert.Equal(10m, resultado.Troco);
        Assert.Equal(StatusSuite.AguardandoLimpeza, resultado.StatusSuite);
        Assert.Equal((short?)1, _caixa.QuantidadeOsFechadas);
        Assert.Collection(_lancamentos.OrderBy(l => l.Valor),
            l => Assert.Equal(20m, l.Valor),   // dinheiro menos troco
            l => Assert.Equal(30m, l.Valor));
        Assert.All(_lancamentos, l => Assert.Equal(NaturezaLancamento.Credito, l.Natureza));
        await _uow.Received(1).SalvarAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Sem_controle_de_limpeza_a_suite_fica_livre()
    {
        var servico = CriarServico(controlaLimpeza: false);

        var resultado = await servico.ReceberAsync(100, Pagamento(dinheiro: 50m));

        Assert.Equal(StatusSuite.Livre, resultado.StatusSuite);
    }

    [Fact]
    public async Task Com_caixa_fechado_o_pagamento_e_recusado()
    {
        var servico = CriarServico(abrirCaixa: false);

        await Assert.ThrowsAsync<RegraNegocioException>(() => servico.ReceberAsync(100, Pagamento(dinheiro: 50m)));
        await _uow.DidNotReceive().SalvarAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Os_inexistente_retorna_nao_encontrado()
    {
        var servico = CriarServico();

        await Assert.ThrowsAsync<NaoEncontradoException>(() => servico.ReceberAsync(999, Pagamento(dinheiro: 50m)));
    }
}
