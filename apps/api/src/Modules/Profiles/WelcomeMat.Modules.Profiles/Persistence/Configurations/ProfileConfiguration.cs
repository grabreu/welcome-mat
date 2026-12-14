using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WelcomeMat.Modules.Profiles.Domain;

namespace WelcomeMat.Modules.Profiles.Persistence.Configurations;

public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.HasKey(x => x.UserId);

        builder.Property(x => x.UserId)
            .ValueGeneratedNever();

        builder.Property(x => x.DisplayName)
            .HasMaxLength(50);

        builder.Property(x => x.Theme)
            .HasConversion<string>()
            .HasMaxLength(10);
    }
}
