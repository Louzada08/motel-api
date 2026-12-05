using Motel.Core.Common;

namespace Motel.Core.Entities;

/// <summary>Produto ou serviço vendido na recepção (TB_PRODUTOS).</summary>
public sealed class Produto
{
    public const int TamanhoDescricao = 40;
    public const int TamanhoDescricaoCardapio = 100;

    public short Id { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public string? DescricaoCardapio { get; private set; }
    public short GrupoId { get; private set; }
    public decimal Valor { get; private set; }
    public decimal? ValorCusto { get; private set; }
    public short QuantidadeAlmoxarifado { get; private set; }
    public short QuantidadeRecepcao { get; private set; }
    public short QuantidadeMinima { get; private set; }
    /// <summary>Tipo do item (PRO_TIPO), 1 caractere.</summary>
    public string Tipo { get; private set; } = "P";
    public bool ExibeNoCardapio { get; private set; }
    public bool Inativo { get; private set; }

    private Produto() { }

    public static Produto Criar(string descricao, short grupoId, decimal valor, decimal? valorCusto,
        short quantidadeMinima, string tipo, bool exibeNoCardapio, string? descricaoCardapio)
    {
        var produto = new Produto();
        produto.Atualizar(descricao, grupoId, valor, valorCusto, quantidadeMinima, tipo, exibeNoCardapio, descricaoCardapio);
        return produto;
    }

    public void Atualizar(string descricao, short grupoId, decimal valor, decimal? valorCusto,
        short quantidadeMinima, string tipo, bool exibeNoCardapio, string? descricaoCardapio)
    {
        Descricao = Guard.TextoObrigatorio(descricao, "Descrição do produto", TamanhoDescricao);
        DescricaoCardapio = Guard.TextoOpcional(descricaoCardapio, "Descrição no cardápio", TamanhoDescricaoCardapio);
        GrupoId = Guard.Positivo(grupoId, "Grupo");
        Valor = Guard.NaoNegativo(valor, "Valor");
        ValorCusto = valorCusto is null ? null : Guard.NaoNegativo(valorCusto.Value, "Valor de custo");
        if (quantidadeMinima < 0)
            throw new RegraNegocioException("Quantidade mínima não pode ser negativa.");
        QuantidadeMinima = quantidadeMinima;
        Tipo = Guard.TextoObrigatorio(tipo, "Tipo", 1).ToUpperInvariant();
        ExibeNoCardapio = exibeNoCardapio;
    }

    public void Inativar() => Inativo = true;

    public void Reativar() => Inativo = false;

    public bool EstoqueAbaixoDoMinimo => QuantidadeRecepcao < QuantidadeMinima;

    /// <summary>Baixa o estoque da recepção ao vender para uma suíte.</summary>
    public void BaixarEstoqueRecepcao(short quantidade, bool permiteEstoqueNegativo)
    {
        Guard.Positivo(quantidade, "Quantidade");
        if (Inativo)
            throw new RegraNegocioException($"O produto '{Descricao}' está inativo.");
        if (!permiteEstoqueNegativo && QuantidadeRecepcao < quantidade)
            throw new RegraNegocioException(
                $"Estoque insuficiente de '{Descricao}' na recepção (disponível: {QuantidadeRecepcao}).");

        QuantidadeRecepcao -= quantidade;
    }

    /// <summary>Devolve ao estoque da recepção (cancelamento de item).</summary>
    public void EstornarEstoqueRecepcao(short quantidade)
    {
        Guard.Positivo(quantidade, "Quantidade");
        QuantidadeRecepcao += quantidade;
    }
}
