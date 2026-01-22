using Microsoft.AspNetCore.Http;
using SMS.Application.Interfaces;

namespace SMS.Infrastructure.Services;

/// <summary>
/// Service for accessing current request language from Accept-Language header
/// </summary>
public class LanguageService : ILanguageService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LanguageService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string CurrentLanguage
    {
        get
        {
            var acceptLanguage = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].FirstOrDefault();
            
            if (string.IsNullOrWhiteSpace(acceptLanguage))
            {
                return "ar"; // Default to Arabic
            }

            // Parse Accept-Language header (e.g., "en-US,en;q=0.9,ar;q=0.8")
            var languages = acceptLanguage.Split(',')
                .Select(lang => lang.Split(';')[0].Trim().ToLower())
                .ToList();

            // Check for English first
            if (languages.Any(lang => lang.StartsWith("en")))
            {
                return "en";
            }

            // Check for Arabic
            if (languages.Any(lang => lang.StartsWith("ar")))
            {
                return "ar";
            }

            // Default to Arabic if no match
            return "ar";
        }
    }

    public bool IsArabic => CurrentLanguage == "ar";
    public bool IsEnglish => CurrentLanguage == "en";

    public string GetLocalizedName(string? nameAr, string? nameEn)
    {
        if (IsEnglish && !string.IsNullOrWhiteSpace(nameEn))
        {
            return nameEn;
        }

        // Default to Arabic or fallback to English if Arabic is empty
        return !string.IsNullOrWhiteSpace(nameAr) ? nameAr : nameEn ?? string.Empty;
    }
}
