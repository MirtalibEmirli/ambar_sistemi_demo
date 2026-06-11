using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Security.Encryption;

/// <summary>
/// Builds the symmetric signing key + credentials from the configured secret.
/// </summary>
public static class SecurityKeyHelper
{
    public static SecurityKey CreateSecurityKey(string securityKey)
        => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));

    public static SigningCredentials CreateSigningCredentials(SecurityKey securityKey)
        => new(securityKey, SecurityAlgorithms.HmacSha256Signature);
}
