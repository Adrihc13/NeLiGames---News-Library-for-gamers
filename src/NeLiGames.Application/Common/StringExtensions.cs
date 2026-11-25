namespace NeLiGames.Application.Common;

public static class StringExtensions
{
    // Turns empty or whitespace-only optional text into null, and trims the rest.
    public static string? NormalizeOptional(this string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
