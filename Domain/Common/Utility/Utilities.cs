using System.Security.Cryptography;
using System.Text;

namespace Domain.Common.Utility;

/// <summary>
/// Pure domain helpers. No framework / HttpContext dependency lives here:
/// the current user id is resolved through <c>ICurrentUserService</c> in the
/// Application/Infrastructure layers instead of a static accessor.
/// </summary>
public static class Utilities
{
    /// <summary>
    /// Deterministic SHA-256 hash (Base64) used for password storage and comparison.
    /// </summary>
    public static string HashPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    /// <summary>
    /// Verifies a plain password against a stored SHA-256 hash.
    /// </summary>
    public static bool VerifyPassword(string password, string? storedHash)
        => !string.IsNullOrEmpty(storedHash) && HashPassword(password) == storedHash;

    /// <summary>
    /// On a server (IS_SERVER=true or Production) returns Baku local time (UTC+4),
    /// otherwise the machine local time. Keeps audit timestamps consistent on hosting.
    /// </summary>
    public static DateTime GetDateTimeNowByEnvironment()
    {
        bool isServer = Environment.GetEnvironmentVariable("IS_SERVER") == "true"
                     || Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";
        return isServer ? DateTime.UtcNow.AddHours(4) : DateTime.Now;
    }
}
