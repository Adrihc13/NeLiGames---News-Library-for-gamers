namespace NeLiGames.Domain.Entities;

public class Platform
{
    // Business limits shared by every layer (database, services and forms).
    // const (not static readonly) so they can be used in attributes like [StringLength].
    public const int NameMaxLength = 100;
    public const int ManufacturerMaxLength = 100;

    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Manufacturer { get; set; }
    public int? ReleaseYear { get; set; }

    public ICollection<Game> Games { get; set; } = new List<Game>();
}
