using Microsoft.Extensions.Time.Testing;
using Motel.Application.Common;
using Motel.Application.Suites;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Enums;
using Motel.Core.Interfaces;
using NSubstitute;

namespace Motel.Tests.Application;

public class CheckInServiceTests
{
    private readonly ISuiteRepository _suites = Substitute.For<ISuiteRepository>();
    private readonly IOrdemServicoRepository _ordens = Substitute.For<IOrdemServicoRepository>();
    private readonly ICaixaRepository _caixas = Substitute.For<ICaixaRepository>();
    private readonly IParametrosRepository _parametrosRepo = Substitute.For<IParametrosRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly CheckInService _servico;
    private readonly SessaoCaixa _caixa = SessaoCaixa.Abrir("1", "FRENTE", 1, "01", Fabricas.Entrada);

    public CheckInServiceTests()
    {
        var parametros = ParametrosSistema.Criar("00.000.000/0001-00", "FRENTE", true);
        parametros.RegistrarAberturaCaixa("1", "01", Fabricas.Entrada);
        _parametrosRepo.ObterAsync(Arg.Any<CancellationToken>()).Returns(parametros);
        _caixas.ObterAsync("1", Arg.Any<CancellationToken>()).Returns(_caixa);

        // Executa a operação passada para a transação, como o UnitOfWork real.
        _uow.ExecutarEmTransacaoAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(c => c.Arg<Func<CancellationToken, Task>>()(CancellationToken.None));

        var usuario = Substitute.For<IUsuarioAtual>();
        usuario.Id.Returns(1);
        _servico = new CheckInService(_suites, _ordens, _caixas, _parametrosRepo, usuario,
            new FakeTimeProvider(new DateTimeOffset(Fabricas.Entrada)), _uow);
    }

    [Fact]
    public async Task Suite_livre_e_ocupada_e_o_caixa_conta_a_os()
    {
        var suite = Suite.Criar(4, 1);
        _suites.ObterAsync(4, Arg.Any<CancellationToken>()).Returns(suite);
        _ordens.When(o => o.Adicionar(Arg.Any<OrdemServico>()))
            .Do(c => typeof(OrdemServico).GetProperty(nameof(OrdemServico.Id))!.SetValue(c.Arg<OrdemServico>(), 55L));

        var resultado = await _servico.AbrirOrdemServicoAsync(4, new AbrirOrdemServicoRequest("ABC1234", "Uno", null, false));

        Assert.Equal(StatusSuite.Ocupada, resultado.Status);
        Assert.Equal(55L, resultado.OrdemServicoId);
        Assert.Equal((short?)1, _caixa.QuantidadeOsAbertas);
    }

    [Fact]
    public async Task Suite_ocupada_nao_recebe_nova_entrada()
    {
        _suites.ObterAsync(1, Arg.Any<CancellationToken>()).Returns(Fabricas.SuiteOcupada());

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            _servico.AbrirOrdemServicoAsync(1, new AbrirOrdemServicoRequest(null, null, null, false)));
        _ordens.DidNotReceive().Adicionar(Arg.Any<OrdemServico>());
    }
}
