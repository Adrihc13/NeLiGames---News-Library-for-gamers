using NeLiGames.Application.Common;
using NeLiGames.Application.DTOs;

namespace NeLiGames.Application.Interfaces;

public interface IGameService
{
    // When platformId is provided, only the games of that platform are returned.
    Task<IReadOnlyList<GameDto>> GetAllAsync(
        int? platformId = null,
        CancellationToken cancellationToken = default);

    Task<GameDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    // Returns the id of the new game.
    Task<Result<int>> CreateAsync(
        GameInputDto input,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(
        int id,
        GameInputDto input,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}
