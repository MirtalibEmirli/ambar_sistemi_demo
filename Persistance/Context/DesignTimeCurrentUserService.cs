using Application.Common.Interfaces.Services;

namespace Persistance.Context;

/// <summary>
/// No-op <see cref="ICurrentUserService"/> used at design time (migrations) and during
/// seeding, where there is no HTTP request / authenticated user.
/// </summary>
public sealed class DesignTimeCurrentUserService : ICurrentUserService
{
    public string? UserId => null;
    public Guid? UserGuid => null;
    public string? UserName => null;
    public string? Email => null;
    public bool IsAuthenticated => false;
    public IReadOnlyList<string> Roles => Array.Empty<string>();
    public bool HasRole(string role) => false;
}
