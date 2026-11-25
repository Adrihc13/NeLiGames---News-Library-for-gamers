using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NeLiGames.Application.Common;
using NeLiGames.Application.DTOs;
using NeLiGames.Application.Errors;
using NeLiGames.Application.Interfaces;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Application.Services;

public class GameService(IApplicationDbContext context) : IGameService
{
    // Shared projection: game.Platform.Name becomes a JOIN in the same SQL statement.
    private static readonly Expression<Func<Game, GameDto>> ToDto = game =>
        new GameDto(
            game.Id,
            game.Title,
            game.ReleaseDate,
            game.CoverUrl,
            game.Summary,
            game.PlatformId,
            game.Platform.Name);

    public async Task<IReadOnlyList<GameDto>> GetAllAsync(
        int? platformId = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.Games.AsQueryable();

        // The filter is only added to the SQL query when a platform is requested.
        if (platformId is not null)
        {
            query = query.Where(game => game.PlatformId == platformId);
        }

        return await query
            .OrderBy(game => game.Title)
            .Select(ToDto)
            .ToListAsync(cancellationToken);
    }

    public async Task<GameDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await context.Games
            .Where(game => game.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Result<int>> CreateAsync(
        GameInputDto input,
        CancellationToken cancellationToken = default)
    {
        var title = input.Title?.Trim();

        if (string.IsNullOrEmpty(title))
        {
            return Result<int>.Failure(GameErrors.TitleRequired());
        }

        if (!await PlatformExistsAsync(input.PlatformId, cancellationToken))
        {
            return Result<int>.Failure(GameErrors.PlatformNotFound(input.PlatformId));
        }

        var game = new Game
        {
            Title = title,
            ReleaseDate = input.ReleaseDate,
            CoverUrl = input.CoverUrl.NormalizeOptional(),
            Summary = input.Summary.NormalizeOptional(),
            PlatformId = input.PlatformId
        };

        context.Games.Add(game);
        await context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(game.Id);
    }

    public async Task<Result> UpdateAsync(
        int id,
        GameInputDto input,
        CancellationToken cancellationToken = default)
    {
        var game = await context.Games
            .FirstOrDefaultAsync(game => game.Id == id, cancellationToken);

        if (game is null)
        {
            return Result.Failure(GameErrors.NotFound(id));
        }

        var title = input.Title?.Trim();

        if (string.IsNullOrEmpty(title))
        {
            return Result.Failure(GameErrors.TitleRequired());
        }

        if (!await PlatformExistsAsync(input.PlatformId, cancellationToken))
        {
            return Result.Failure(GameErrors.PlatformNotFound(input.PlatformId));
        }

        game.Title = title;
        game.ReleaseDate = input.ReleaseDate;
        game.CoverUrl = input.CoverUrl.NormalizeOptional();
        game.Summary = input.Summary.NormalizeOptional();
        game.PlatformId = input.PlatformId;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var game = await context.Games
            .FirstOrDefaultAsync(game => game.Id == id, cancellationToken);

        if (game is null)
        {
            return Result.Failure(GameErrors.NotFound(id));
        }

        context.Games.Remove(game);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private Task<bool> PlatformExistsAsync(
        int platformId,
        CancellationToken cancellationToken)
    {
        return context.Platforms.AnyAsync(
            platform => platform.Id == platformId,
            cancellationToken);
    }
}
