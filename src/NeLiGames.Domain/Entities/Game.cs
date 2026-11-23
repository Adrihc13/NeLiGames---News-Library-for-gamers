namespace NeLiGames.Domain.Entities;

public class Game
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public string? CoverUrl { get; set; }
    public string? Summary { get; set; }
    public long? IgdbId { get; set; }

    public int PlatformId { get; set; }
    public Platform Platform { get; set; } = null!;
}
