using Microsoft.EntityFrameworkCore;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Persistence.Configurations;

namespace WelcomeMat.Modules.Profiles.Persistence;

public class ProfilesDbContext(DbContextOptions<ProfilesDbContext> options) : DbContext(options)
{
    public const string Schema = "profiles";

    public DbSet<Profile> Profiles => Set<Profile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.ApplyConfiguration(new ProfileConfiguration());
    }
}
