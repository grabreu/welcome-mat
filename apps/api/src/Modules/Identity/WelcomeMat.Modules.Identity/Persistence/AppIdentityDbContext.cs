using Microsoft.EntityFrameworkCore;

namespace WelcomeMat.Modules.Identity.Persistence;

public class AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : DbContext(options)
{
    public const string Schema = "identity";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
    }
}
