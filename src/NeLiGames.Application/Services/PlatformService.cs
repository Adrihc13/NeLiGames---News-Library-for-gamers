using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NeLiGames.Application.Common;
using NeLiGames.Application.DTOs;
using NeLiGames.Application.Errors;
using NeLiGames.Application.Interfaces;
using NeLiGames.Domain.Common;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Application.Services;

public class PlatformService(IApplicationDbContext context) : IPlatformService
{
    // Shared projection: EF Core translates it to SQL, so only the needed columns are read
    // and GameCount becomes a COUNT subquery in the same statement.
    private static readonly Expression<Func<Platform, PlatformDto>> ToDto = platform =>
        new PlatformDto(
            platform.Id,
            platform.Name,
            platform.Manufacturer,
            platform.ReleaseYear,
            platform.Games.Count);

    public async Task<IReadOnlyList<PlatformDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Platforms
            .OrderBy(platform => platform.Name)
            .Select(ToDto)
            .ToListAsync(cancellationToken);
    }

    public async Task<PlatformDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await context.Platforms
            .Where(platform => platform.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Result<int>> CreateAsync(
        PlatformInputDto input,
        CancellationToken cancellationToken = default)
    {
        if (Validate(input) is { } error)
        {
            return Result<int>.Failure(error);
        }

        var name = input.Name.Trim();

        if (await NameExistsAsync(name, excludeId: null, cancellationToken))
        {
            return Result<int>.Failure(PlatformErrors.DuplicateName(name));
        }

        var platform = new Platform
        {
            Name = name,
            Manufacturer = input.Manufacturer.NormalizeOptional(),
            ReleaseYear = input.ReleaseYear
        };

        context.Platforms.Add(platform);
        await context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(platform.Id);
    }

    public async Task<Result> UpdateAsync(
        int id,
        PlatformInputDto input,
        CancellationToken cancellationToken = default)
    {
        var platform = await context.Platforms
            .FirstOrDefaultAsync(platform => platform.Id == id, cancellationToken);

        if (platform is null)
        {
            return Result.Failure(PlatformErrors.NotFound(id));
        }

        if (Validate(input) is { } error)
        {
            return Result.Failure(error);
        }

        var name = input.Name.Trim();

        if (await NameExistsAsync(name, excludeId: id, cancellationToken))
        {
            return Result.Failure(PlatformErrors.DuplicateName(name));
        }

        platform.Name = name;
        platform.Manufacturer = input.Manufacturer.NormalizeOptional();
        platform.ReleaseYear = input.ReleaseYear;

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var platform = await context.Platforms
            .FirstOrDefaultAsync(platform => platform.Id == id, cancellationToken);

        if (platform is null)
        {
            return Result.Failure(PlatformErrors.NotFound(id));
        }

        var gameCount = await context.Games
            .CountAsync(game => game.PlatformId == id, cancellationToken);

        if (gameCount > 0)
        {
            return Result.Failure(PlatformErrors.HasGames(gameCount));
        }

        context.Platforms.Remove(platform);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    // Rules that only need the input (no database access).
    // Returns the first broken rule, or null when the input is valid.
    private static Error? Validate(PlatformInputDto input)
    {
        var name = input.Name?.Trim();

        if (string.IsNullOrEmpty(name))
        {
            return PlatformErrors.NameRequired();
        }

        if (name.Length > Platform.NameMaxLength)
        {
            return PlatformErrors.NameTooLong(Platform.NameMaxLength);
        }

        if (input.Manufacturer.NormalizeOptional()?.Length > Platform.ManufacturerMaxLength)
        {
            return PlatformErrors.ManufacturerTooLong(Platform.ManufacturerMaxLength);
        }

        // Pattern matching: true only when there is a year and it is outside the range.
        if (input.ReleaseYear is < ReleaseYearLimits.Min or > ReleaseYearLimits.Max)
        {
            return PlatformErrors.InvalidReleaseYear(ReleaseYearLimits.Min, ReleaseYearLimits.Max);
        }

        return null;
    }

    // Case-insensitive check ("ps1" == "PS1"). ToLower() is translated to lower() in SQLite
    // and LOWER() in SQL Server, so it works with both providers.
    private Task<bool> NameExistsAsync(
        string name,
        int? excludeId,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.ToLowerInvariant();

        return context.Platforms.AnyAsync(
            platform => platform.Name.ToLower() == normalizedName
                && (excludeId == null || platform.Id != excludeId),
            cancellationToken);
    }
}
