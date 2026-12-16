using System.Net.Http.Headers;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace WelcomeMat.IntegrationTests.TestSupport;

public static class TestTokens
{
    public const string SigningKey = "integration-tests-signing-key-not-a-secret";
    public const string Issuer = "welcome-mat-tests";
    public const string Audience = "welcome-mat-tests";

    public static AuthenticationHeaderValue Bearer(Guid userId, string email) => new("Bearer", Create(userId, email));

    private static string Create(Guid userId, string email)
    {
        var now = DateTime.UtcNow;

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.AddMinutes(5),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = userId.ToString(),
                [JwtRegisteredClaimNames.Email] = email,
            },
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256),
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
