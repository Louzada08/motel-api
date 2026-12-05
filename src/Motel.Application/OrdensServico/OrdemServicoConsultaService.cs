using Motel.Core.Common;
using Motel.Core.Enums;
using Motel.Core.Interfaces;

namespace Motel.Application.OrdensServico;

public interface IOrdemServicoConsultaService
{
    Task<OrdemServicoDto> ObterAsync(long id, CancellationToken cancellationToken = default);
    Task<ContaDto> ObterContaAsync(long id, TipoPeriodo? tipo, CancellationToken cancellationToken = default);
}

public sealed class OrdemServicoConsultaService(
    IOrdemServicoRepository ordensServico,
    IProdutoRepository produtos,
    IValorUsoService valorUso,
    TimeProvider relogio) : IOrdemServicoConsultaService
{
    public async Task<OrdemServicoDto> ObterAsync(long id, CancellationToken cancellationToken = default)
        => await produtos.MontarDtoAsync(await ordensServico.ObterOuFalharAsync(id, cancellationToken), cancellationToken);

    public async Task<ContaDto> ObterContaAsync(long id, TipoPeriodo? tipo, CancellationToken cancellationToken = default)
    {
        var os = await ordensServico.ObterOuFalharAsync(id, cancellationToken);
        var entrada = os.Entrada ?? throw new RegraNegocioException($"A OS {id} não possui data de entrada.");

        var saidaRegistrada = os.Saida is not null;
        var saida = os.Saida ?? relogio.GetLocalNow().DateTime;
        var uso = os.TotalUso ?? 0;
        var descricao = os.DescricaoTabelaPreco;

        if (!saidaRegistrada && !os.Fechada)
        {
            var resultado = await valorUso.CalcularAsync(os, saida, tipo, cancellationToken);
            uso = resultado.Valor;
            descricao = resultado.Descricao;
        }

        var consumo = os.TotalConsumo ?? 0;
        var incidentes = os.ValorIncidente ?? 0;
        var deposito = os.Deposito ?? 0;
        return new ContaDto(os.Id, entrada, saida, saida - entrada, saidaRegistrada, uso, consumo, incidentes,
            deposito, uso + consumo + incidentes - deposito, descricao);
    }
}
