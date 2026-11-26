using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NeLiGames.Application.Interfaces;
using NeLiGames.Domain.Entities;
using NeLiGames.Infrastructure.Identity;

namespace NeLiGames.Infrastructure.Persistence;

// IdentityDbContext adds the Identity tables (AspNetUsers, AspNetRoles, AspNetUserRoles...)
// to the same database as the domain tables.
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options), IApplicationDbContext
{
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Must be called first: it configures the Identity tables, keys and indexes.
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
