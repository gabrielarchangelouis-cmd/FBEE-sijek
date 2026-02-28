public static class InitialsHelper
{
    public static string Build(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "NA";

        var parts = fullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
            return "NA";

        var initials = string.Concat(parts.Select(p => char.ToUpperInvariant(p[0])));
        return initials.Length > 6 ? initials.Substring(0, 6) : initials;
    }
}
