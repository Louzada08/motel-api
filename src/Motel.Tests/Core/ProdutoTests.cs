using Motel.Core.Common;

namespace Motel.Tests.Core;

public class ProdutoTests
{
    [Fact]
    public void Baixa_estoque_da_recepcao()
    {
        var produto = Fabricas.Produto(estoque: 5);

        produto.BaixarEstoqueRecepcao(3, permiteEstoqueNegativo: false);

        Assert.Equal(2, produto.QuantidadeRecepcao);
    }

    [Fact]
    public void Estoque_insuficiente_e_recusado_quando_nao_permite_negativo()
    {
        var produto = Fabricas.Produto(estoque: 1);

        Assert.Throws<RegraNegocioException>(() => produto.BaixarEstoqueRecepcao(2, permiteEstoqueNegativo: false));
    }

    [Fact]
    public void Estoque_pode_ficar_negativo_quando_o_parametro_permite()
    {
        var produto = Fabricas.Produto(estoque: 1);

        produto.BaixarEstoqueRecepcao(2, permiteEstoqueNegativo: true);

        Assert.Equal(-1, produto.QuantidadeRecepcao);
    }

    [Fact]
    public void Produto_inativo_nao_pode_ser_vendido()
    {
        var produto = Fabricas.Produto(estoque: 5);
        produto.Inativar();

        Assert.Throws<RegraNegocioException>(() => produto.BaixarEstoqueRecepcao(1, false));
    }

    [Theory]
    [InlineData("", 10)]
    [InlineData("Água", -1)]
    public void Dados_invalidos_sao_recusados(string descricao, decimal valor)
    {
        Assert.Throws<RegraNegocioException>(() =>
            global::Motel.Core.Entities.Produto.Criar(descricao, 1, valor, null, 0, "P", false, null));
    }
}
