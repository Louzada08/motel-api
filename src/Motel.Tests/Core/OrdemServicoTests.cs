using Motel.Core.Common;
using Motel.Core.Entities;

namespace Motel.Tests.Core;

public class OrdemServicoTests
{
    [Fact]
    public void Abrir_normaliza_placa_e_inicia_valores_zerados()
    {
        var os = Fabricas.OrdemAberta();

        Assert.Equal("ABC1D23", os.Placa);
        Assert.False(os.Fechada);
        Assert.Equal(0, os.Subtotal);
    }

    [Fact]
    public void Lancar_o_mesmo_produto_acumula_no_mesmo_item()
    {
        var os = Fabricas.OrdemAberta();
        var produto = Fabricas.Produto(valor: 7.50m);

        os.AdicionarItem(produto, 2);
        os.AdicionarItem(produto, 1);

        var item = Assert.Single(os.Itens);
        Assert.Equal(3, item.Quantidade);
        Assert.Equal(22.50m, os.TotalConsumo);
    }

    [Fact]
    public void Remover_todas_as_unidades_exclui_o_item()
    {
        var os = Fabricas.OrdemAberta();
        var produto = Fabricas.Produto(valor: 5m);
        os.AdicionarItem(produto, 2);

        os.RemoverItem(produto.Id, 2);

        Assert.Empty(os.Itens);
        Assert.Equal(0m, os.TotalConsumo);
    }

    [Fact]
    public void Nao_remove_mais_do_que_foi_lancado()
    {
        var os = Fabricas.OrdemAberta();
        var produto = Fabricas.Produto();
        os.AdicionarItem(produto, 1);

        Assert.Throws<RegraNegocioException>(() => os.RemoverItem(produto.Id, 2));
    }

    [Fact]
    public void Pagamento_calcula_troco_e_fecha_a_os()
    {
        var os = Fabricas.OrdemAberta();
        os.AdicionarItem(Fabricas.Produto(valor: 10m), 2);
        os.RegistrarSaida(Fabricas.Entrada.AddHours(2), valorUso: 50m, "NORMAL");

        var troco = os.ReceberPagamento(new Pagamento(dinheiro: 50m, cartaoDebito: 30m, cartaoCredito: 0, carteira: 0,
            desconto: 5m), "10", "01", usuarioId: 7);

        Assert.Equal(15m, troco); // a pagar: 50 + 20 - 5 = 65; recebido 80
        Assert.True(os.Fechada);
        Assert.Equal(35m, os.Dinheiro);
        Assert.Equal(30m, os.CartaoDebito);
        Assert.Equal(80m, os.TotalPago);
        Assert.Equal(7, os.UsuarioId);
    }

    [Fact]
    public void Pagamento_insuficiente_e_recusado()
    {
        var os = Fabricas.OrdemAberta();
        os.RegistrarSaida(Fabricas.Entrada.AddHours(1), 40m, null);

        Assert.Throws<RegraNegocioException>(() =>
            os.ReceberPagamento(new Pagamento(30m, 0, 0, 0), "10", "01", 1));
    }

    [Fact]
    public void Troco_nao_pode_sair_do_cartao()
    {
        var os = Fabricas.OrdemAberta();
        os.RegistrarSaida(Fabricas.Entrada.AddHours(1), 40m, null);

        Assert.Throws<RegraNegocioException>(() =>
            os.ReceberPagamento(new Pagamento(0, 50m, 0, 0), "10", "01", 1));
    }

    [Fact]
    public void Pagamento_exige_saida_registrada()
    {
        var os = Fabricas.OrdemAberta();

        Assert.Throws<RegraNegocioException>(() =>
            os.ReceberPagamento(new Pagamento(100m, 0, 0, 0), "10", "01", 1));
    }

    [Fact]
    public void Os_fechada_nao_aceita_consumo()
    {
        var os = Fabricas.OrdemAberta();
        os.RegistrarSaida(Fabricas.Entrada.AddHours(1), 10m, null);
        os.ReceberPagamento(new Pagamento(10m, 0, 0, 0), "10", "01", 1);

        Assert.Throws<RegraNegocioException>(() => os.AdicionarItem(Fabricas.Produto(), 1));
    }

    [Fact]
    public void Saida_anterior_a_entrada_e_recusada()
    {
        var os = Fabricas.OrdemAberta();

        Assert.Throws<RegraNegocioException>(() => os.RegistrarSaida(Fabricas.Entrada.AddMinutes(-1), 10m, null));
    }
}
