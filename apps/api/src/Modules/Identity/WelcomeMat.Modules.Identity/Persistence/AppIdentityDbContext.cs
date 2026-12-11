using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WelcomeMat.Modules.Identity.Domain;

namespace WelcomeMat.Modules.Identity.Persistence;

public class AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : IdentityUserContext<ApplicationUser, Guid>(options)
{
    public const string Schema = "identity";

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(Schema);
    }
}
