using Motel.Application.Common;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Enums;
using Motel.Core.Interfaces;

namespace Motel.Application.Caixa;

/// <summary>Abertura, fechamento, sangria, reforço e saldo do frente de caixa.</summary>
public interface ICaixaService
{
    Task<CaixaDto> ObterAtualAsync(CancellationToken cancellationToken = default);
    Task<CaixaDto> AbrirAsync(AbrirCaixaRequest request, CancellationToken cancellationToken = default);
    Task<CaixaDto> FecharAsync(CancellationToken cancellationToken = default);
    Task<CaixaDto> LancarSangriaAsync(LancamentoCaixaRequest request, CancellationToken cancellationToken = default);
    Task<CaixaDto> LancarReforcoAsync(LancamentoCaixaRequest request, CancellationToken cancellationToken = default);
}

public sealed class CaixaService(
    ICaixaRepository caixas,
    IParametrosRepository parametrosRepository,
    IUsuarioAtual usuarioAtual,
    TimeProvider relogio,
    IUnitOfWork unitOfWork) : ICaixaService
{
    public async Task<CaixaDto> ObterAtualAsync(CancellationToken cancellationToken = default)
    {
        var parametros = await parametrosRepository.ObterAsync(cancellationToken);
        var caixaId = parametros.UltimoCaixaId
            ?? throw new RegraNegocioException("Nenhum caixa foi aberto até agora.");
        return await MontarDtoAsync(await ObterCaixaAsync(caixaId, cancellationToken), cancellationToken);
    }

    public async Task<CaixaDto> AbrirAsync(AbrirCaixaRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var parametros = await parametrosRepository.ObterAsync(cancellationToken);
        var agora = Agora();

        var novoId = parametros.ProximoCaixaId();
        var caixa = SessaoCaixa.Abrir(novoId, parametros.ExigirContaFrenteCaixa(), usuarioAtual.Id, request.Turno, agora);
        parametros.RegistrarAberturaCaixa(novoId, caixa.Turno, agora);
        caixas.Adicionar(caixa);

        if (request.ValorInicial > 0)
        {
            var lancamento = new NovoLancamento(NaturezaLancamento.Credito, request.ValorInicial,
                $"CAIXA INICIAL - CAIXA {novoId}", parametros.PlanoContaCaixaInicial,
                parametros.TipoPagamentoCaixaInicialId, parametros.CentroCustoVendaId, parametros.ClientePadraoId);
            caixas.AdicionarMovimento(MovimentoCaixa.Lancar(caixa, lancamento, agora, usuarioAtual.Id));
        }

        await unitOfWork.SalvarAsync(cancellationToken);
        return await MontarDtoAsync(caixa, cancellationToken);
    }

    public async Task<CaixaDto> FecharAsync(CancellationToken cancellationToken = default)
    {
        var parametros = await parametrosRepository.ObterAsync(cancellationToken);
        var caixa = await ObterCaixaAsync(parametros.ExigirCaixaAberto(), cancellationToken);

        caixa.Fechar(usuarioAtual.Id, Agora());
        parametros.RegistrarFechamentoCaixa();

        await unitOfWork.SalvarAsync(cancellationToken);
        return await MontarDtoAsync(caixa, cancellationToken);
    }

    public Task<CaixaDto> LancarSangriaAsync(LancamentoCaixaRequest request, CancellationToken cancellationToken = default)
        => LancarAsync(request, NaturezaLancamento.Debito, p => p.PlanoContaSangria, p => p.CentroCustoDespesaId, cancellationToken);

    public Task<CaixaDto> LancarReforcoAsync(LancamentoCaixaRequest request, CancellationToken cancellationToken = default)
        => LancarAsync(request, NaturezaLancamento.Credito, p => p.PlanoContaReforco, p => p.CentroCustoVendaId, cancellationToken);

    private async Task<CaixaDto> LancarAsync(LancamentoCaixaRequest request, NaturezaLancamento natureza,
        Func<ParametrosSistema, string?> planoConta, Func<ParametrosSistema, long?> centroCusto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var parametros = await parametrosRepository.ObterAsync(cancellationToken);
        var caixa = await ObterCaixaAsync(parametros.ExigirCaixaAberto(), cancellationToken);

        var lancamento = new NovoLancamento(natureza, request.Valor, request.Historico, planoConta(parametros),
            parametros.TipoPagamentoDinheiroId, centroCusto(parametros), parametros.ClientePadraoId);
        caixas.AdicionarMovimento(MovimentoCaixa.Lancar(caixa, lancamento, Agora(), usuarioAtual.Id));

        await unitOfWork.SalvarAsync(cancellationToken);
        return await MontarDtoAsync(caixa, cancellationToken);
    }

    private async Task<SessaoCaixa> ObterCaixaAsync(string id, CancellationToken cancellationToken)
        => await caixas.ObterAsync(id, cancellationToken) ?? throw new NaoEncontradoException("Caixa", id);

    private async Task<CaixaDto> MontarDtoAsync(SessaoCaixa caixa, CancellationToken cancellationToken)
    {
        var movimentos = await caixas.ListarMovimentosAsync(caixa.Id, cancellationToken);

        var porTipo = movimentos
            .GroupBy(m => m.TipoPagamentoId)
            .Select(g =>
            {
                var entradas = g.Where(m => m.Natureza == NaturezaLancamento.Credito).Sum(m => m.Valor);
                var saidas = g.Where(m => m.Natureza == NaturezaLancamento.Debito).Sum(m => m.Valor);
                return new TotalTipoPagamentoDto(g.Key, entradas, saidas, entradas - saidas);
            })
            .OrderBy(t => t.TipoPagamentoId)
            .ToList();

        var totalEntradas = porTipo.Sum(t => t.Entradas);
        var totalSaidas = porTipo.Sum(t => t.Saidas);
        return new CaixaDto(caixa.Id, caixa.ContaId, caixa.Turno, caixa.EstaAberta, caixa.Abertura, caixa.Fechamento,
            caixa.QuantidadeOsAbertas ?? 0, caixa.QuantidadeOsFechadas ?? 0,
            totalEntradas, totalSaidas, totalEntradas - totalSaidas, porTipo);
    }

    private DateTime Agora() => relogio.GetLocalNow().DateTime;
}
