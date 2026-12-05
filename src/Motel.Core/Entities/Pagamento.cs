using Motel.Core.Common;

namespace Motel.Core.Entities;

/// <summary>Valores informados no recebimento de uma OS.</summary>
public sealed record Pagamento
{
    public Pagamento(decimal dinheiro, decimal cartaoDebito, decimal cartaoCredito, decimal carteira,
        decimal cortesia = 0, decimal desconto = 0, decimal acrescimo = 0)
    {
        Dinheiro = Guard.NaoNegativo(dinheiro, "Dinheiro");
        CartaoDebito = Guard.NaoNegativo(cartaoDebito, "Cartão de débito");
        CartaoCredito = Guard.NaoNegativo(cartaoCredito, "Cartão de crédito");
        Carteira = Guard.NaoNegativo(carteira, "Carteira");
        Cortesia = Guard.NaoNegativo(cortesia, "Cortesia");
        Desconto = Guard.NaoNegativo(desconto, "Desconto");
        Acrescimo = Guard.NaoNegativo(acrescimo, "Acréscimo");
    }

    public decimal Dinheiro { get; }
    public decimal CartaoDebito { get; }
    public decimal CartaoCredito { get; }
    public decimal Carteira { get; }
    public decimal Cortesia { get; }
    public decimal Desconto { get; }
    public decimal Acrescimo { get; }

    public decimal TotalRecebido => Dinheiro + CartaoDebito + CartaoCredito + Carteira;
}
