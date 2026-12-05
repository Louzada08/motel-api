using Motel.Core.Entities;

namespace Motel.Tests;

internal static class Fabricas
{
    public static readonly DateTime Entrada = new(2026, 12, 5, 14, 0, 0);

    public static Produto Produto(decimal valor = 10m, short estoque = 0)
    {
        var produto = global::Motel.Core.Entities.Produto.Criar("Refrigerante", 1, valor, 3m, 2, "P", true, null);
        if (estoque > 0)
            produto.EstornarEstoqueRecepcao(estoque);
        return produto;
    }

    public static OrdemServico OrdemAberta(DateTime? entrada = null)
        => OrdemServico.Abrir(1, entrada ?? Entrada, "10", "01", 1, "abc1d23", "Gol", null);

    public static Suite SuiteOcupada(long os = 100)
    {
        var suite = Suite.Criar(1, 1, "01");
        suite.Ocupar(os);
        return suite;
    }
}
