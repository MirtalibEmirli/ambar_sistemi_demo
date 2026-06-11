using Domain.Entities;
using Domain.Security;

namespace Application.Common.Interfaces.Services;

/// <summary>
/// Issues JWT access tokens for authenticated users.
/// Implemented in the Infrastructure layer.
/// </summary>
public interface IJwtTokenService
{
    AccessToken GenerateToken(User user, IEnumerable<string> roles);
}
