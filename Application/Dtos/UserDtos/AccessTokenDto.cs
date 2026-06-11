namespace Application.Dtos.UserDtos;

/// <summary>Login response payload carrying the issued JWT.</summary>
public class AccessTokenDto
{
    public string Token { get; set; } = default!;
    public DateTime Expiration { get; set; }
    public string RefreshToken { get; set; } = default!;
    public DateTime RefreshTokenExpiration { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = default!;
    public List<string> Roles { get; set; } = new();
}
