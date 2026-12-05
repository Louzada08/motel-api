using System.Text;

namespace Motel.Infra.Seguranca;

/// <summary>
/// Porte do <c>Crypt.Encripta</c> do sistema legado (App_Code/Util/Crypt.cs + Base64.cs):
/// embaralha bits com XOR pela chave fixa e codifica num Base64 próprio, que sempre termina com "==".
/// <para>
/// Não é hash: é reversível e a chave fica no código. Use apenas para validar as senhas já gravadas
/// e migre para PBKDF2 assim que possível.
/// </para>
/// </summary>
internal static class SenhaLegada
{
    private const string Chave = "HDEGW";
    private const string AlfabetoBase64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

    private static readonly Encoding Windows1252 = ObterWindows1252();

    public static string Criptografar(string senha)
    {
        ArgumentNullException.ThrowIfNull(senha);
        return CodificarBase64Legado(Embaralhar(Windows1252.GetBytes(senha), Windows1252.GetBytes(Chave)));
    }

    /// <summary>Algoritmo S001 do legado.</summary>
    private static byte[] Embaralhar(byte[] texto, byte[] chave)
    {
        var bitsChave = new bool[chave.Length * 8];
        for (var i = 0; i < chave.Length; i++)
            for (var j = 7; j >= 0; j--)
                bitsChave[i * 8 + (7 - j)] = (chave[i] & (1 << j)) != 0;

        var tamanho = texto.Length;
        var resultado = new byte[tamanho];
        var posicaoChave = 0;

        for (var cont = 0; cont < tamanho; cont++)
        {
            var bitsPares = new List<bool>(4);
            var bitsImpares = new List<bool>(4);

            for (var j = 7; j >= 0; j--)
            {
                // Bits ímpares vêm do caractere atual; pares, do caractere espelhado.
                var origem = (j & 1) != 0 ? texto[cont] : texto[tamanho - cont - 1];
                var bit = ((origem & (1 << j)) != 0) ^ bitsChave[posicaoChave];
                ((j & 1) != 0 ? bitsImpares : bitsPares).Add(bit);

                posicaoChave = (posicaoChave + 1) % bitsChave.Length;
            }

            // "pp + pi" lido do bit menos significativo para o mais significativo (RetAsc).
            var bits = bitsPares.Concat(bitsImpares).ToArray();
            var valor = 0;
            for (var i = 0; i <= 7; i++)
                if (bits[i]) valor |= 1 << i;
            resultado[cont] = (byte)valor;
        }

        return resultado;
    }

    /// <summary>Base64.Encode do legado, com as mesmas regras de preenchimento (sempre "==" no final).</summary>
    private static string CodificarBase64Legado(byte[] dados)
    {
        var saida = new StringBuilder();
        for (var n = 0; n < dados.Length; n += 3)
        {
            int c1 = dados[n];
            var c2 = n + 1 < dados.Length ? dados[n + 1] : 0;
            var c3 = n + 2 < dados.Length ? dados[n + 2] : 0;

            var w1 = c1 / 4;
            var w2 = (c1 & 3) * 16 + c2 / 16;
            var w3 = dados.Length >= n + 2 ? (c2 & 15) * 4 + c3 / 64 : -1;
            var w4 = dados.Length >= n + 3 ? c3 & 63 : -1;

            saida.Append(AlfabetoBase64[w1]).Append(AlfabetoBase64[w2]);
            if (w3 >= 0) saida.Append(AlfabetoBase64[w3]);
            if (w4 >= 0) saida.Append(AlfabetoBase64[w4]);
        }

        return saida.Append("==").ToString();
    }

    private static Encoding ObterWindows1252()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(1252);
    }
}
