namespace Motel.Core.Common;

internal static class Guard
{
    public static string TextoObrigatorio(string? valor, string campo, int tamanhoMaximo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new RegraNegocioException($"{campo} é obrigatório.");

        var texto = valor.Trim();
        if (texto.Length > tamanhoMaximo)
            throw new RegraNegocioException($"{campo} deve ter no máximo {tamanhoMaximo} caracteres.");

        return texto;
    }

    public static string? TextoOpcional(string? valor, string campo, int tamanhoMaximo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        var texto = valor.Trim();
        if (texto.Length > tamanhoMaximo)
            throw new RegraNegocioException($"{campo} deve ter no máximo {tamanhoMaximo} caracteres.");

        return texto;
    }

    public static decimal NaoNegativo(decimal valor, string campo)
    {
        if (valor < 0)
            throw new RegraNegocioException($"{campo} não pode ser negativo.");
        return valor;
    }

    public static short Positivo(short valor, string campo)
    {
        if (valor <= 0)
            throw new RegraNegocioException($"{campo} deve ser maior que zero.");
        return valor;
    }
}
