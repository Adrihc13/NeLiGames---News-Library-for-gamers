using Microsoft.EntityFrameworkCore;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Platform> Platforms { get; }
    DbSet<Game> Games { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
