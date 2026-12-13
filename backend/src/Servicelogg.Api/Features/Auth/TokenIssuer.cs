using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Auth;

public class TokenIssuer(IOptions<JwtOptions> options, TimeProvider time)
{
    public static readonly TimeSpan Livslangd = TimeSpan.FromMinutes(15);

    public (string Token, DateTime ExpiresAt) CreateToken(AppUser user, string role)
    {
        var jwt = options.Value;
        var expiresAt = time.GetUtcNow().Add(Livslangd).UtcDateTime;

        var claims = new List<Claim>
        {
            new("sub", user.Id),
            new("role", role),
            new("name", user.Namn),
        };
        if (user.FartygId is int fartygId) claims.Add(new("fartyg", fartygId.ToString()));
        if (user.TerminalId is int terminalId) claims.Add(new("terminal", terminalId.ToString()));
        if (user.RuttId is int ruttId) claims.Add(new("rutt", ruttId.ToString()));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                SecurityAlgorithms.HmacSha256),
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
}
