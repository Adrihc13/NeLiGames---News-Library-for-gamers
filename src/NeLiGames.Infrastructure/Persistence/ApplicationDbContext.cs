using Microsoft.EntityFrameworkCore;
using NeLiGames.Application.Interfaces;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
