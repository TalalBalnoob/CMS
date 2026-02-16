using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

public static class SlugHelper {
    public static string GenerateSlug(string phrase) {
        string normalized = phrase.ToLowerInvariant();

        // Remove accents
        normalized = RemoveDiacritics(normalized);

        // Remove invalid chars
        normalized = Regex.Replace(normalized, @"[^a-z0-9\s-]", "");

        // Convert multiple spaces into one
        normalized = Regex.Replace(normalized, @"\s+", " ").Trim();

        // Replace spaces with hyphens
        normalized = normalized.Replace(" ", "-");

        return normalized;
    }

    private static string RemoveDiacritics(string text) {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var c in normalized) {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}