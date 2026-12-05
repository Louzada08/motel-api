using System.Text;

namespace Motel.Tests.Infra;

/// <summary>
/// Cópia LITERAL do algoritmo do sistema legado (App_Code/Util/Crypt.cs S001 e Base64.Encode),
/// usada só como referência para provar que o porte gera o mesmo resultado.
/// Não alterar: o objetivo é ser idêntico ao original.
/// </summary>
#pragma warning disable CA1305, CA1307, CA1310, IDE0059
internal static class AlgoritmoLegadoReferencia
{
    private static readonly Encoding W1252 = CriarEncoding();

    private static Encoding CriarEncoding()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(1252);
    }

    public static string Encripta(string vgSt) => Encode(S001(vgSt, "HDEGW"));

    private static int Asc(string chr) => W1252.GetBytes(chr)[0];

    private static string Chr(int asc) => W1252.GetString([Convert.ToByte(asc)]);

    private static int RetAsc(string Bin)
    {
        int i, RetVal;
        RetVal = 0;
        for (i = 0; i <= 7; i++)
        {
            RetVal += (int)(Convert.ToInt32(Bin.Substring(i, 1)) * Math.Pow(2, i));
        }
        return RetVal;
    }

		private static string S001(string Exp, string Chv)
		{
			string RetVal, ExpChv, pi, pp;
			int i, j, Cont, t, ContChv;
			string[] Dados;
			byte bit;

			t = Exp.Length;
			Dados = new string[t];

			ExpChv = "";

			//vamos montar a chave para encriptação
			for (i = 0; i < Chv.Length; i++)
			{
				for (j = 7; j >= 0; j--)
				{
					bit = Convert.ToByte((Asc(Chv.Substring(i, 1)) & (long)Math.Pow(2, j)) != 0);
					ExpChv += Convert.ToString(bit);
				}
			}

			//vamos misturar os bits da string
			ContChv = 0;
			for (Cont = 0; Cont < t; Cont++)
			{
				pp = "";
				pi = "";
				for (j = 7; j >= 0; j--)
				{
					// se ímpar...
					if ((j & 1) != 0)
					{
						//usa o primeiro char
						bit = Convert.ToByte(((Asc(Exp.Substring(Cont, 1)) & (long)Math.Pow(2, j)) != 0) ^
																	(Convert.ToInt32(ExpChv.Substring(ContChv, 1)) != 0));
						pi += Convert.ToString(bit);
					}
					// par
					else
					{
						// usa o último char
						bit = Convert.ToByte(((Asc(Exp.Substring(t - Cont - 1, 1)) & (long)Math.Pow(2, j)) != 0) ^
																	(Convert.ToInt32(ExpChv.Substring(ContChv, 1)) != 0));
						pp += Convert.ToString(bit);
					}
					ContChv += 1;
					if (ContChv == ExpChv.Length) ContChv = 0;
				}
				Dados[Cont] = (pp + pi);
			}

			//agora vamos montar a string já encriptada para retorno
			RetVal = "";
			for (i = 0; i < t; i++)
			{
				RetVal += Chr(RetAsc(Dados[i]));
			}

			return RetVal;
		}

    private const string Base64Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

    private static string MimeEncode(int intIn) => intIn >= 0 ? Base64Chars.Substring(intIn, 1) : "";

		private static string Encode(string strIn)
		{
			int c1, c2, c3, w1, w2, w3, w4, n;
			string strOut = "";
			for (n = 0; n < strIn.Length; n += 3)
			{
				c1 = 0; c2 = 0; c3 = 0;
				w1 = -1; w2 = -1; w3 = -1; w4 = -1;
				c1 = Asc(strIn.Substring(n, 1));
				if (n + 1 < strIn.Length)
					c2 = Asc(strIn.Substring(n + 1, 1));
				if (n + 2 < strIn.Length)
					c3 = Asc(strIn.Substring(n + 2, 1));
				w1 = Convert.ToInt32(c1 / 4);
				w2 = (c1 & 3) * 16 + Convert.ToInt32(c2 / 16);
				if (strIn.Length >= n + 2) w3 = (c2 & 15) * 4 + Convert.ToInt32(c3 / 64);
				if (strIn.Length >= n + 3) w4 = (c3 & 63);
				strOut += MimeEncode(w1) + MimeEncode(w2) + MimeEncode(w3) + MimeEncode(w4);
			}
			return strOut + "==";
		}
}
#pragma warning restore CA1305, CA1307, CA1310, IDE0059
