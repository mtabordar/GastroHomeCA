using System.Globalization;
using System.Text;

namespace GastroHomeCA.Application.Common;

/// <summary>
/// Fuzzy matching of receipt line names against known product names.
/// </summary>
public static class ProductNameMatcher
{
    private const double SimilarityThreshold = 0.6;
    private const int ContainmentMinLength = 4;

    /// <summary>
    /// Finds the best matching product for a receipt line name, or null when no
    /// known product is similar enough.
    /// </summary>
    public static (int Id, string Name)? BestMatch(string candidateName, IEnumerable<(int Id, string Name)> products)
    {
        var candidate = Normalize(candidateName);
        if (string.IsNullOrEmpty(candidate))
        {
            return null;
        }

        (int Id, string Name)? best = null;
        var bestScore = 0d;

        foreach (var product in products)
        {
            var name = Normalize(product.Name);
            if (string.IsNullOrEmpty(name))
            {
                continue;
            }

            var score = Score(candidate, name);
            if (score > bestScore)
            {
                bestScore = score;
                best = product;
            }
        }

        return bestScore >= SimilarityThreshold ? best : null;
    }

    private static double Score(string candidate, string name)
    {
        var distance = Levenshtein(candidate, name);
        var maxLen = Math.Max(candidate.Length, name.Length);
        var similarity = 1d - (double)distance / maxLen;

        var shorter = candidate.Length <= name.Length ? candidate : name;
        var longer = candidate.Length <= name.Length ? name : candidate;
        if (shorter.Length >= ContainmentMinLength && longer.Contains(shorter))
        {
            similarity = Math.Max(similarity, 0.85);
        }

        return similarity;
    }

    internal static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(value.Length);

        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            builder.Append(char.IsLetterOrDigit(ch) ? char.ToLowerInvariant(ch) : ' ');
        }

        return string.Join(' ', builder.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    internal static int Levenshtein(string a, string b)
    {
        if (a.Length == 0) return b.Length;
        if (b.Length == 0) return a.Length;

        var previous = new int[b.Length + 1];
        var current = new int[b.Length + 1];

        for (var j = 0; j <= b.Length; j++)
        {
            previous[j] = j;
        }

        for (var i = 1; i <= a.Length; i++)
        {
            current[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                current[j] = Math.Min(
                    Math.Min(current[j - 1] + 1, previous[j] + 1),
                    previous[j - 1] + cost);
            }

            (previous, current) = (current, previous);
        }

        return previous[b.Length];
    }
}