using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Infrastructure.Persistence.Configurations;

public class PlatformConfiguration : IEntityTypeConfiguration<Platform>
{
    public void Configure(EntityTypeBuilder<Platform> builder)
    {
        builder.Property(p => p.Name)
            .HasMaxLength(Platform.NameMaxLength);

        builder.HasIndex(p => p.Name)
            .IsUnique();

        builder.Property(p => p.Manufacturer)
            .HasMaxLength(Platform.ManufacturerMaxLength);
    }
}
