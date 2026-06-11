using System.Globalization;
using System.Text.Json;
using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Localization;

/// <summary>
/// Loads JSON resource files (API/Resources/{az,en,ru}.json) once and resolves
/// message keys against the current request culture, falling back to az then the key.
/// </summary>
public class LocalizationService : ILocalizationService
{
    private const string DefaultCulture = "az";
    private static readonly string[] SupportedCultures = { "az", "en", "ru" };

    private readonly Dictionary<string, Dictionary<string, string>> _resources = new(StringComparer.OrdinalIgnoreCase);

    public LocalizationService(IHostEnvironment environment, ILogger<LocalizationService> logger)
    {
        var resourcesPath = Path.Combine(environment.ContentRootPath, "Resources");

        foreach (var culture in SupportedCultures)
        {
            var filePath = Path.Combine(resourcesPath, $"{culture}.json");
            try
            {
                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                              ?? new Dictionary<string, string>();
                    _resources[culture] = new Dictionary<string, string>(map, StringComparer.OrdinalIgnoreCase);
                }
                else
                {
                    _resources[culture] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    logger.LogWarning("Localization file not found: {FilePath}", filePath);
                }
            }
            catch (Exception ex)
            {
                _resources[culture] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                logger.LogError(ex, "Failed to load localization file: {FilePath}", filePath);
            }
        }
    }

    public string this[string key] => GetString(key);

    public string GetString(string key) => GetString(key, CurrentCulture());

    public string GetString(string key, string culture)
    {
        if (string.IsNullOrWhiteSpace(key))
            return string.Empty;

        if (_resources.TryGetValue(culture, out var map) && map.TryGetValue(key, out var value))
            return value;

        if (_resources.TryGetValue(DefaultCulture, out var defaultMap) && defaultMap.TryGetValue(key, out var defaultValue))
            return defaultValue;

        // Last resort: return the key itself so nothing crashes.
        return key;
    }

    private static string CurrentCulture()
    {
        var twoLetter = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
        return SupportedCultures.Contains(twoLetter) ? twoLetter : DefaultCulture;
    }
}
