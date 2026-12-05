using Motel.Core.Common;

namespace Motel.Core.Entities;

/// <summary>Item consumido em uma OS (TB_OS_ITENS). Chave: OS + produto.</summary>
public sealed class ItemOrdemServico
{
    public long OrdemServicoId { get; private set; }
    public short ProdutoId { get; private set; }
    public short Quantidade { get; private set; }
    public short? QuantidadePendente { get; private set; }
    public decimal ValorUnitario { get; private set; }
    public bool? Frigobar { get; private set; }
    public bool? Cancelado { get; private set; }

    private ItemOrdemServico() { }

    internal ItemOrdemServico(long ordemServicoId, short produtoId, decimal valorUnitario)
    {
        OrdemServicoId = ordemServicoId;
        ProdutoId = produtoId;
        ValorUnitario = valorUnitario;
        QuantidadePendente = 0;
        Frigobar = false;
        Cancelado = false;
    }

    public decimal Total => Quantidade * ValorUnitario;

    internal void Adicionar(short quantidade) => Quantidade = checked((short)(Quantidade + quantidade));

    internal void Remover(short quantidade)
    {
        if (quantidade > Quantidade)
            throw new RegraNegocioException(
                $"Não é possível remover {quantidade} unidade(s): o item possui {Quantidade}.");
        Quantidade = (short)(Quantidade - quantidade);
    }
}
