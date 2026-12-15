using System.Security.Claims;
using System.Text;
using BobaShop.Application.Auth;
using BobaShop.Domain.Entities;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BobaShop.Infrastructure.Auth;

public sealed class JwtTokenService(AuthOptions settings) : IJwtTokenService
{
    public (string Token, DateTime ExpiresAt) CreateToken(User user, string role)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(settings.ExpiryMinutes);
        var id = user.UserID.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer, Audience = settings.Audience, IssuedAt = now, NotBefore = now, Expires = expires,
            Subject = new ClaimsIdentity([
                new Claim("sub", id), new Claim("userId", id), new Claim("role", role), new Claim("email", user.Email),
                new Claim(ClaimTypes.NameIdentifier, id), new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, role), new Claim(ClaimTypes.Email, user.Email),
                new Claim("jti", Guid.NewGuid().ToString("N"))
            ]),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)), SecurityAlgorithms.HmacSha256)
        };
        return (new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }
}
