using System.ComponentModel.DataAnnotations;
using Motel.Core.Entities;
using Motel.Core.Enums;

namespace Motel.Application.OrdensServico;

public sealed record ItemOrdemServicoDto(short ProdutoId, string Descricao, short Quantidade, decimal ValorUnitario, decimal Total);

public sealed record OrdemServicoDto(
    long Id, short? SuiteId, DateTime? Entrada, DateTime? Saida, bool Fechada, string? Placa, string? Veiculo,
    string? Cliente, bool VaiPernoitar, decimal TotalUso, decimal TotalConsumo, decimal ValorIncidente,
    decimal Deposito, decimal Desconto, decimal Acrescimo, decimal Cortesia, decimal TotalPago, decimal Troco,
    string? CaixaId, string? DescricaoTabelaPreco, IReadOnlyList<ItemOrdemServicoDto> Itens)
{
    public static OrdemServicoDto De(OrdemServico os, IReadOnlyDictionary<short, Produto> produtos) => new(
        os.Id, os.SuiteId, os.Entrada, os.Saida, os.Fechada, os.Placa, os.Veiculo, os.Cliente, os.VaiPernoitar,
        os.TotalUso ?? 0, os.TotalConsumo ?? 0, os.ValorIncidente ?? 0, os.Deposito ?? 0, os.Desconto ?? 0,
        os.Acrescimo ?? 0, os.Cortesia, os.TotalPago ?? 0, os.Troco ?? 0, os.CaixaId, os.DescricaoTabelaPreco,
        os.Itens
            .Select(i => new ItemOrdemServicoDto(
                i.ProdutoId,
                produtos.TryGetValue(i.ProdutoId, out var p) ? p.Descricao : $"Produto {i.ProdutoId}",
                i.Quantidade, i.ValorUnitario, i.Total))
            .ToList());
}

/// <summary>Prévia da conta. Se a saída ainda não foi registrada, o uso é calculado até agora.</summary>
public sealed record ContaDto(
    long OrdemServicoId, DateTime Entrada, DateTime Saida, TimeSpan Permanencia, bool SaidaRegistrada,
    decimal ValorUso, decimal Consumo, decimal Incidentes, decimal Deposito, decimal ValorAPagar, string? DescricaoTabelaPreco);

public sealed record LancarItemRequest(
    [Range(1, short.MaxValue)] short ProdutoId,
    [Range(1, 999)] short Quantidade);

public sealed record PagamentoRequest(
    [Range(typeof(decimal), "0", "999999.99")] decimal Dinheiro,
    [Range(typeof(decimal), "0", "999999.99")] decimal CartaoDebito,
    [Range(typeof(decimal), "0", "999999.99")] decimal CartaoCredito,
    [Range(typeof(decimal), "0", "999999.99")] decimal Carteira,
    [Range(typeof(decimal), "0", "999999.99")] decimal Cortesia,
    [Range(typeof(decimal), "0", "999999.99")] decimal Desconto,
    [Range(typeof(decimal), "0", "999999.99")] decimal Acrescimo,
    TipoPeriodo? TipoPeriodo);

public sealed record RecebimentoDto(long OrdemServicoId, decimal ValorPago, decimal Troco, StatusSuite StatusSuite);
