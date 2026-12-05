using Motel.Application.Common;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Enums;
using Motel.Core.Interfaces;
using Motel.Core.Pricing;

namespace Motel.Application.OrdensServico;

/// <summary>Busca a tabela de preços da categoria da suíte e calcula o valor de uso de uma OS.</summary>
public interface IValorUsoService
{
    Task<ResultadoPermanencia> CalcularAsync(OrdemServico ordemServico, DateTime saida, TipoPeriodo? tipo,
        CancellationToken cancellationToken = default);
}

public sealed class ValorUsoService(
    ISuiteRepository suites,
    ITabelaPrecoRepository tabelaPreco,
    ICalculadoraPermanencia calculadora) : IValorUsoService
{
    public async Task<ResultadoPermanencia> CalcularAsync(OrdemServico ordemServico, DateTime saida, TipoPeriodo? tipo,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ordemServico);
        var entrada = ordemServico.Entrada
            ?? throw new RegraNegocioException($"A OS {ordemServico.Id} não possui data de entrada.");
        var suiteId = ordemServico.SuiteId
            ?? throw new RegraNegocioException($"A OS {ordemServico.Id} não está vinculada a uma suíte.");

        var suite = await suites.ObterAsync(suiteId, cancellationToken)
            ?? throw new NaoEncontradoException("Suíte", suiteId);
        var categoriaId = suite.CategoriaId
            ?? throw new RegraNegocioException($"A suíte {suite.Id} não possui categoria cadastrada.");

        var tipoPeriodo = tipo ?? (ordemServico.VaiPernoitar ? TipoPeriodo.Pernoite : TipoPeriodo.Permanencia);
        var faixas = await tabelaPreco.ObterFaixasAsync(categoriaId, entrada, tipoPeriodo, cancellationToken);
        return calculadora.Calcular(faixas, entrada, saida, tipoPeriodo);
    }
}
