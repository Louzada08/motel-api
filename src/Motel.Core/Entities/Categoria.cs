using Motel.Core.Common;

namespace Motel.Core.Entities;

/// <summary>Categoria de suíte (TB_CATEGORIA).</summary>
public sealed class Categoria
{
    public const int TamanhoNome = 20;
    public const int TamanhoAbreviatura = 4;

    public short Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Abreviatura { get; private set; } = string.Empty;

    private Categoria() { }

    public static Categoria Criar(string nome, string abreviatura)
    {
        var categoria = new Categoria();
        categoria.Atualizar(nome, abreviatura);
        return categoria;
    }

    public void Atualizar(string nome, string abreviatura)
    {
        Nome = Guard.TextoObrigatorio(nome, "Nome da categoria", TamanhoNome);
        Abreviatura = Guard.TextoObrigatorio(abreviatura, "Abreviatura", TamanhoAbreviatura).ToUpperInvariant();
    }
}
