namespace SMS.Application.Interfaces;

/// <summary>
/// Service for accessing current request language from Accept-Language header
/// </summary>
public interface ILanguageService
{
    /// <summary>
    /// Gets the current language from Accept-Language header (defaults to 'ar' if not specified)
    /// Returns 'ar' for Arabic or 'en' for English
    /// </summary>
    string CurrentLanguage { get; }
    
    /// <summary>
    /// Checks if current language is Arabic
    /// </summary>
    bool IsArabic { get; }
    
    /// <summary>
    /// Checks if current language is English
    /// </summary>
    bool IsEnglish { get; }
    
    /// <summary>
    /// Gets the localized name based on current language
    /// Returns nameAr if Arabic, nameEn if English (falls back to nameAr if nameEn is null/empty)
    /// </summary>
    string GetLocalizedName(string? nameAr, string? nameEn);
}
