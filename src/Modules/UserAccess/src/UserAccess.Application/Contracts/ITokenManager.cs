using System.Security.Claims;

namespace UserAccess.Application.Contracts;

public interface ITokenManager
{
    string RefreshTokenForUserAsync(ClaimsPrincipal principal);
    string CreateTokenForUserAsync(string id, string email, string userRole);
}