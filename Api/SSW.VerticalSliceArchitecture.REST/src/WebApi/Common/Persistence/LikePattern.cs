namespace SSW.VerticalSliceArchitecture.Common.Persistence;

/// <summary>Builds <c>LIKE</c> patterns for the "contains" filters of the list endpoints.</summary>
/// <remarks>
/// Used with <c>EF.Functions.Like(column, pattern, LikePattern.EscapeCharacter)</c>. Case sensitivity
/// follows the column's collation, which is case-insensitive on a default SQL Server install.
/// </remarks>
public static class LikePattern
{
    public const string EscapeCharacter = "\\";

    /// <summary>
    /// A pattern that matches any value containing <paramref name="value"/>, with the wildcard
    /// characters a caller typed escaped so that "50%" means the text "50%", not "50 then anything".
    /// </summary>
    public static string Contains(string value)
    {
        ThrowIfNull(value);

        var escaped = value
            .Replace(EscapeCharacter, EscapeCharacter + EscapeCharacter, StringComparison.Ordinal)
            .Replace("%", EscapeCharacter + "%", StringComparison.Ordinal)
            .Replace("_", EscapeCharacter + "_", StringComparison.Ordinal)
            .Replace("[", EscapeCharacter + "[", StringComparison.Ordinal);

        return $"%{escaped}%";
    }
}
