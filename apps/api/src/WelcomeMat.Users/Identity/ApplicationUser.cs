using Microsoft.AspNetCore.Identity;

namespace WelcomeMat.Users.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public const int MaxEmailLength = 256;
    public const int MaxDisplayNameLength = 50;

    public string? DisplayName { get; set; }
    public DateTimeOffset? OnboardedAt { get; set; }
}
