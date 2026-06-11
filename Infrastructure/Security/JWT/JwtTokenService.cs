using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Application.Common.Interfaces.Services;
using Domain.Entities;
using Domain.Security;
using Infrastructure.Security.Encryption;
using Microsoft.Extensions.Options;

namespace Infrastructure.Security.JWT;

/// <summary>
/// Issues signed JWT access tokens (HMAC-SHA256) with identity and role claims.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly TokenOptions _tokenOptions;

    public JwtTokenService(IOptions<TokenOptions> tokenOptions)
        => _tokenOptions = tokenOptions.Value;

    public AccessToken GenerateToken(User user, IEnumerable<string> roles)
    {
        var nowUtc = DateTime.UtcNow;
        var accessExpiration = nowUtc.AddMinutes(_tokenOptions.AccessTokenExpirationMinutes);

        var securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey);
        var signingCredentials = SecurityKeyHelper.CreateSigningCredentials(securityKey);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var jwt = new JwtSecurityToken(
            issuer: _tokenOptions.Issuer,
            audience: _tokenOptions.Audience,
            claims: claims,
            notBefore: nowUtc,
            expires: accessExpiration,
            signingCredentials: signingCredentials);

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);

        return new AccessToken
        {
            Token = token,
            Expiration = accessExpiration,
            RefreshToken = GenerateRefreshToken(),
            RefreshTokenExpiration = nowUtc.AddMinutes(_tokenOptions.RefreshTokenExpirationMinutes)
        };
    }

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes);
    }
}
