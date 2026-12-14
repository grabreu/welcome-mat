using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using WelcomeMat.Modules.Identity.Domain;

namespace WelcomeMat.Modules.Identity.Services;

public record TokenDto(string AccessToken);

public interface ITokenService
{
    TokenDto GenerateToken(ApplicationUser user);
}

public class TokenService(IOptions<JwtOptions> options, TimeProvider timeProvider) : ITokenService
{
    public TokenDto GenerateToken(ApplicationUser user)
    {
        var jwt = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(jwt.Lifetime),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                [JwtRegisteredClaimNames.Email] = user.Email!,
            },
            SigningCredentials = new SigningCredentials(jwt.CreateSecurityKey(), SecurityAlgorithms.HmacSha256),
        };

        return new TokenDto(new JsonWebTokenHandler().CreateToken(descriptor));
    }
}
