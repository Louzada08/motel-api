using Motel.Application.Common;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Enums;
using Motel.Core.Interfaces;

namespace Motel.Application.OrdensServico;

/// <summary>Recebimento da conta: fecha a OS, libera a suíte (ou manda para limpeza) e lança no caixa.</summary>
public interface IPagamentoService
{
    Task<RecebimentoDto> ReceberAsync(long ordemServicoId, PagamentoRequest request, CancellationToken cancellationToken = default);
}

public sealed class PagamentoService(
    IOrdemServicoRepository ordensServico,
    ISuiteRepository suites,
    ICaixaRepository caixas,
    IParametrosRepository parametrosRepository,
    IValorUsoService valorUso,
    IUsuarioAtual usuarioAtual,
    TimeProvider relogio,
    IUnitOfWork unitOfWork) : IPagamentoService
{
    public async Task<RecebimentoDto> ReceberAsync(long ordemServicoId, PagamentoRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var parametros = await parametrosRepository.ObterAsync(cancellationToken);
        var caixaId = parametros.ExigirCaixaAberto();
        var caixa = await caixas.ObterAsync(caixaId, cancellationToken)
            ?? throw new NaoEncontradoException("Caixa", caixaId);

        var os = await ordensServico.ObterOuFalharAsync(ordemServicoId, cancellationToken);
        var suiteId = os.SuiteId
            ?? throw new RegraNegocioException($"A OS {ordemServicoId} não está vinculada a uma suíte.");
        var suite = await suites.ObterAsync(suiteId, cancellationToken)
            ?? throw new NaoEncontradoException("Suíte", suiteId);

        var agora = relogio.GetLocalNow().DateTime;
        if (os.Saida is null)
        {
            // Pagamento com a suíte ainda ocupada: a saída é registrada agora.
            var resultado = await valorUso.CalcularAsync(os, agora, request.TipoPeriodo, cancellationToken);
            os.RegistrarSaida(agora, resultado.Valor, resultado.Descricao);
        }

        var pagamento = new Pagamento(request.Dinheiro, request.CartaoDebito, request.CartaoCredito, request.Carteira,
            request.Cortesia, request.Desconto, request.Acrescimo);
        var troco = os.ReceberPagamento(pagamento, caixa.Id, caixa.Turno, usuarioAtual.Id);

        suite.ConcluirAtendimento(parametros.ControlaLimpeza);
        caixa.RegistrarOsFechada();
        LancarRecebimentos(caixa, parametros, os, suite, pagamento, troco, agora);

        await unitOfWork.SalvarAsync(cancellationToken);
        return new RecebimentoDto(os.Id, pagamento.TotalRecebido - troco, troco, suite.Status);
    }

    /// <summary>Um crédito por forma de pagamento: o saldo do caixa por tipo sai destes lançamentos.</summary>
    private void LancarRecebimentos(SessaoCaixa caixa, ParametrosSistema parametros, OrdemServico os, Suite suite,
        Pagamento pagamento, decimal troco, DateTime agora)
    {
        var historico = $"COMANDA {os.Id}, SUITE {suite.Id}";
        (FormaPagamento Forma, decimal Valor)[] valores =
        [
            (FormaPagamento.Dinheiro, pagamento.Dinheiro - troco),
            (FormaPagamento.CartaoDebito, pagamento.CartaoDebito),
            (FormaPagamento.CartaoCredito, pagamento.CartaoCredito),
            (FormaPagamento.Carteira, pagamento.Carteira),
        ];

        foreach (var (forma, valor) in valores.Where(v => v.Valor > 0))
        {
            var lancamento = new NovoLancamento(NaturezaLancamento.Credito, valor, historico,
                parametros.PlanoContaVendaServicos, parametros.TipoPagamentoPara(forma),
                parametros.CentroCustoVendaId, parametros.ClientePadraoId, os.Id);
            caixas.AdicionarMovimento(MovimentoCaixa.Lancar(caixa, lancamento, agora, usuarioAtual.Id));
        }
    }
}
