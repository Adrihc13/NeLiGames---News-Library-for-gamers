using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Infrastructure.Persistence.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.Property(g => g.Title)
            .HasMaxLength(Game.TitleMaxLength);

        builder.Property(g => g.CoverUrl)
            .HasMaxLength(Game.CoverUrlMaxLength);

        builder.HasOne(g => g.Platform)
            .WithMany(p => p.Games)
            .HasForeignKey(g => g.PlatformId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => new { g.IgdbId, g.PlatformId })
            .IsUnique();
    }
}
