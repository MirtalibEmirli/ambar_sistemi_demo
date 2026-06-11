namespace Application.Common.Interfaces.Services;

/// <summary>
/// Resolves message keys (from <c>ResponseMessages</c>) to localized strings
/// based on the current request culture (Accept-Language: az / en / ru).
/// </summary>
public interface ILocalizationService
{
    /// <summary>Localized text for <paramref name="key"/> in the current culture.</summary>
    string this[string key] { get; }

    /// <summary>Localized text for <paramref name="key"/> in the current culture.</summary>
    string GetString(string key);

    /// <summary>Localized text for <paramref name="key"/> in an explicit culture.</summary>
    string GetString(string key, string culture);
}
