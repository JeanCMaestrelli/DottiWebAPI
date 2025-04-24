using System.Text.RegularExpressions;
using System.Text;

namespace DottiWebAPI.Services
{
    public static class Helper
    {
        public static string Normalizar(string texto)
        {
            if (texto == null) return string.Empty;

            // Passo 1: Normaliza a string para decompor caracteres acentuados
            string textoNormalizado = texto.Normalize(NormalizationForm.FormD);

            // Passo 2: Remove os acentos (letras em Unicode combinadas)
            StringBuilder textoSemAcentos = new StringBuilder();
            foreach (char c in textoNormalizado)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    textoSemAcentos.Append(c);
                }
            }

            // Passo 3: Converte de volta ao formato normal
            string textoSemAcentosFinal = textoSemAcentos.ToString().Normalize(NormalizationForm.FormC);

            // Passo 4: Remove caracteres especiais com Regex
            string textoLimpo = Regex.Replace(textoSemAcentosFinal, @"[^a-zA-Z0-9\s]", "");

            return textoLimpo.Trim().Replace(" ","");
        }
    }
}
