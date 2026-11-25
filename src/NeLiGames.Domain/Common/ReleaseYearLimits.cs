namespace NeLiGames.Domain.Common;

// Valid range for release years, shared by Platform.ReleaseYear and Game.ReleaseDate.
public static class ReleaseYearLimits
{
    public const int Min = 1950;
    public const int Max = 2100;
}
