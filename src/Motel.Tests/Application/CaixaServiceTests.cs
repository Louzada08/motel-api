using Microsoft.Extensions.Time.Testing;
using Motel.Application.Caixa;
using Motel.Application.Common;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Enums;
using Motel.Core.Interfaces;
using NSubstitute;

namespace Motel.Tests.Application;

public class CaixaServiceTests
{
    private readonly ICaixaRepository _caixas = Substitute.For<ICaixaRepository>();
    private readonly IParametrosRepository _parametrosRepo = Substitute.For<IParametrosRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly IUsuarioAtual _usuario = Substitute.For<IUsuarioAtual>();
    private readonly List<MovimentoCaixa> _lancamentos = [];
    private readonly ParametrosSistema _parametros = ParametrosSistema.Criar("00.000.000/0001-00", "FRENTE", true);
    private readonly CaixaService _servico;

    public CaixaServiceTests()
    {
        _parametrosRepo.ObterAsync(Arg.Any<CancellationToken>()).Returns(_parametros);
        _caixas.AdicionarMovimento(Arg.Do<MovimentoCaixa>(_lancamentos.Add));
        _caixas.ListarMovimentosAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(_ => _lancamentos);
        _usuario.Id.Returns(3);
        _servico = new CaixaService(_caixas, _parametrosRepo, _usuario,
            new FakeTimeProvider(new DateTimeOffset(Fabricas.Entrada)), _uow);
    }

    [Fact]
    public async Task Abrir_cria_o_proximo_caixa_e_lanca_o_valor_inicial()
    {
        var caixa = await _servico.AbrirAsync(new AbrirCaixaRequest(100m, "01"));

        Assert.Equal("1", caixa.CaixaId);
        Assert.True(caixa.Aberto);
        Assert.Equal(100m, caixa.Saldo);
        Assert.Equal("1", _parametros.ExigirCaixaAberto());
        _caixas.Received(1).Adicionar(Arg.Is<SessaoCaixa>(s => s.Id == "1"));
    }

    [Fact]
    public async Task Nao_abre_caixa_com_outro_aberto()
    {
        _parametros.RegistrarAberturaCaixa("1", "01", Fabricas.Entrada);

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.AbrirAsync(new AbrirCaixaRequest(0, "02")));
    }

    [Fact]
    public async Task Sangria_lanca_debito_e_reduz_o_saldo()
    {
        await _servico.AbrirAsync(new AbrirCaixaRequest(100m, "01"));
        var sessao = SessaoCaixa.Abrir("1", "FRENTE", 3, "01", Fabricas.Entrada);
        _caixas.ObterAsync("1", Arg.Any<CancellationToken>()).Returns(sessao);

        var caixa = await _servico.LancarSangriaAsync(new LancamentoCaixaRequest(40m, "Sangria para cofre"));

        Assert.Equal(60m, caixa.Saldo);
        Assert.Contains(_lancamentos, l => l.Natureza == NaturezaLancamento.Debito && l.Valor == 40m);
    }
}
