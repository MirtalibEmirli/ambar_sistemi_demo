namespace Application.Common.Interfaces.Services;

/// <summary>
/// Resolves the authenticated user from the current request (JWT claims).
/// Injected into handlers and the DbContext so audit stamping stays framework-free.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Raw NameIdentifier claim value, or null when anonymous.</summary>
    string? UserId { get; }

    /// <summary>Strongly-typed user id, or null when anonymous / unparseable.</summary>
    Guid? UserGuid { get; }

    string? UserName { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    IReadOnlyList<string> Roles { get; }
    bool HasRole(string role);
}
