using NeLiGames.Application.Common;
using NeLiGames.Application.DTOs;

namespace NeLiGames.Application.Interfaces;

public interface IPlatformService
{
    Task<IReadOnlyList<PlatformDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<PlatformDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    // Returns the id of the new platform.
    Task<Result<int>> CreateAsync(
        PlatformInputDto input,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(
        int id,
        PlatformInputDto input,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}
