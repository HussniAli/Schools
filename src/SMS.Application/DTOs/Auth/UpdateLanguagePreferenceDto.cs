namespace SMS.Application.DTOs.Auth;

/// <summary>
/// DTO for updating user's language preference
/// </summary>
public class UpdateLanguagePreferenceDto
{
    /// <summary>
    /// Language code (e.g., "ar" or "en")
    /// </summary>
    public string Language { get; set; } = string.Empty;
}
