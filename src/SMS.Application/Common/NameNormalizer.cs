using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SMS.Application.Common;

/// <summary>
/// Utility class for normalizing names in both Arabic and English
/// </summary>
public static class NameNormalizer
{
    /// <summary>
    /// Normalizes a full name for indexing and searching (supports both Arabic and English)
    /// </summary>
    /// <param name="firstName">First name</param>
    /// <param name="secondName">Second name (optional)</param>
    /// <param name="thirdName">Third name (optional)</param>
    /// <param name="fourthName">Fourth name (optional)</param>
    /// <returns>Normalized full name for indexing</returns>
    public static string NormalizeFullName(string firstName, string? secondName = null, string? thirdName = null, string? fourthName = null)
    {
        var parts = new List<string>();
        
        if (!string.IsNullOrWhiteSpace(firstName))
            parts.Add(firstName);
        if (!string.IsNullOrWhiteSpace(secondName))
            parts.Add(secondName);
        if (!string.IsNullOrWhiteSpace(thirdName))
            parts.Add(thirdName);
        if (!string.IsNullOrWhiteSpace(fourthName))
            parts.Add(fourthName);

        var fullName = string.Join(" ", parts);
        return NormalizeString(fullName);
    }

    /// <summary>
    /// Normalizes a string for searching (handles both Arabic and English)
    /// - Converts to lowercase
    /// - Removes diacritics/tashkeel for Arabic
    /// - Removes extra whitespace
    /// - Trims the result
    /// </summary>
    public static string NormalizeString(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Trim and normalize whitespace
        var normalized = input.Trim();
        
        // Remove Arabic diacritics (tashkeel)
        normalized = RemoveArabicDiacritics(normalized);
        
        // Remove English diacritics/accents
        normalized = RemoveDiacritics(normalized);
        
        // Convert to lowercase
        normalized = normalized.ToLowerInvariant();
        
        // Remove extra whitespace
        normalized = Regex.Replace(normalized, @"\s+", " ");
        
        return normalized.Trim();
    }

    /// <summary>
    /// Removes Arabic diacritics (tashkeel) from text
    /// </summary>
    private static string RemoveArabicDiacritics(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        // Arabic diacritics range: U+064B to U+065F, U+0670, U+0640
        var arabicDiacritics = new[]
        {
            '\u064B', '\u064C', '\u064D', '\u064E', '\u064F',
            '\u0650', '\u0651', '\u0652', '\u0653', '\u0654',
            '\u0655', '\u0656', '\u0657', '\u0658', '\u0659',
            '\u065A', '\u065B', '\u065C', '\u065D', '\u065E',
            '\u065F', '\u0670', '\u0640'
        };

        var result = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (!arabicDiacritics.Contains(c))
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }

    /// <summary>
    /// Removes diacritics/accents from text (for English and other languages)
    /// </summary>
    private static string RemoveDiacritics(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
}
