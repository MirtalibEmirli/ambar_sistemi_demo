namespace Domain.Security;

/// <summary>
/// JWT access token bundle returned by the login flow.
/// Produced by the JWT token service in the Infrastructure layer.
/// </summary>
public class AccessToken
{
    public string Token { get; set; } = default!;
    public DateTime Expiration { get; set; }
    public string RefreshToken { get; set; } = default!;
    public DateTime RefreshTokenExpiration { get; set; }
}
