namespace Infrastructure.Security.JWT;

/// <summary>
/// JWT settings bound from the <c>TokenOptions</c> configuration section.
/// </summary>
public class TokenOptions
{
    public string SecurityKey { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int AccessTokenExpirationMinutes { get; set; } = 120;
    public int RefreshTokenExpirationMinutes { get; set; } = 10080; // 7 days
}
