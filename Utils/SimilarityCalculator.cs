using System.Text.RegularExpressions;

namespace SupersetPoAuditor.Utils;

public static class SimilarityCalculator
{
    /// <summary>
    /// Calcula a similaridade entre duas strings usando Levenshtein Distance.
    /// Retorna valor entre 0.0 (totalmente diferente) e 1.0 (idêntico).
    /// 
    /// IMPORTANTE: Confie no LibreTranslate como fonte da verdade.
    /// Se LibreTranslate diz que a tradução deveria ser X, e está Y,
    /// a similaridade baixa indica problema real.
    /// </summary>
    public static double CalculateLevenshteinRatio(string s1, string s2)
    {
        if (string.IsNullOrEmpty(s1) && string.IsNullOrEmpty(s2))
            return 1.0;
        
        if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2))
            return 0.0;

        var normalized1 = Normalize(s1);
        var normalized2 = Normalize(s2);

        int distance = LevenshteinDistance(normalized1, normalized2);
        int maxLength = Math.Max(normalized1.Length, normalized2.Length);

        return 1.0 - (double)distance / maxLength;
    }

    private static string Normalize(string text)
    {
        // Lowercase, trim, collapse whitespace, remove basic punctuation
        text = text.ToLowerInvariant().Trim();
        text = Regex.Replace(text, @"\s+", " ");
        text = Regex.Replace(text, @"[.,;:!?]", "");
        return text;
    }

    private static int LevenshteinDistance(string s1, string s2)
    {
        int[,] d = new int[s1.Length + 1, s2.Length + 1];

        for (int i = 0; i <= s1.Length; i++)
            d[i, 0] = i;

        for (int j = 0; j <= s2.Length; j++)
            d[0, j] = j;

        for (int i = 1; i <= s1.Length; i++)
        {
            for (int j = 1; j <= s2.Length; j++)
            {
                int cost = s1[i - 1] == s2[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
            }
        }

        return d[s1.Length, s2.Length];
    }
}

