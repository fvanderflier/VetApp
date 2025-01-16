using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using UserAccess.Application.Contracts;

namespace Microsoft.Extensions.DependencyInjection;

public class TokenManager(IConfiguration configuration) : ITokenManager
{
    public string CreateTokenForUserAsync(string id, string username, string userRole)
    {
        return new JwtSecurityTokenHandler().WriteToken(CreateToken(id, username, userRole));
    }
    
    public string RefreshTokenForUserAsync(ClaimsPrincipal principal)
    {
        throw new NotImplementedException();
    }

    private JwtSecurityToken CreateToken(string id, string name, string role)
    {
        List<Claim> claims = new List<Claim>()
        {
            new Claim("id", id),
            new Claim("name", name),
            new Claim("role", CaseRole(role))
        };

        var key = new SymmetricSecurityKey(GetBytes(configuration.GetSection("JWT:SecretKey").Value!));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
        var expires = GetExpirationDate();

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expires,
            signingCredentials: cred);
        return token;
    }
    private DateTime GetExpirationDate()
    {
        var expiration = configuration.GetSection("JWT:ExpirationTimeInMinutes").Value!;
        return DateTime.Now.AddMinutes(int.Parse(expiration));
    }
    
    private byte[] GetBytes(string from)
    {
        return Encoding.UTF8.GetBytes(from);
    }
    
    private string CaseRole(string input)
    {
        return input[0].ToString().ToUpper() + input.Substring(1).ToLower();
    }

}