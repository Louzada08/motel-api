namespace Motel.Core.Entities;

/// <summary>Grupo de produtos do cardápio (TB_GRUPOS).</summary>
public sealed class GrupoProduto
{
    public short Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Observacao { get; private set; }

    private GrupoProduto() { }
}
