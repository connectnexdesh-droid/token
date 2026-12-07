using System.Text.RegularExpressions;

namespace TokenExtractor.Services;

public static class TokenParser
{
    private static readonly Regex KeyNamePattern = new(
        @"^[A-Za-z0-9_-]+$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    public static IReadOnlyList<string> ParseKeys(string? keysText)
    {
        if (string.IsNullOrWhiteSpace(keysText))
        {
            return Array.Empty<string>();
        }

        return Regex.Split(keysText, @"[\s,;]+")
            .Select(key => key.Trim())
            .Where(key => key.Length > 0 && KeyNamePattern.IsMatch(key))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public static IReadOnlyList<string> Extract(string? input, string? keysText)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Array.Empty<string>();
        }

        var keys = ParseKeys(keysText);
        if (keys.Count == 0)
        {
            return Array.Empty<string>();
        }

        // Match complete configured key names only. Longer keys are checked first.
        var keyAlternation = string.Join(
            "|",
            keys.OrderByDescending(key => key.Length).Select(Regex.Escape));

        // The value ends at the first semicolon. A line break is a fallback
        // delimiter when a semicolon is missing.
        var pattern = $@"(?<![A-Za-z0-9_])(?:{keyAlternation})\s*=\s*(?<value>[^;\r\n]+)";
        var tokenRegex = new Regex(
            pattern,
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(2));

        var matches = tokenRegex.Matches(input);
        var values = new List<string>(matches.Count);

        foreach (Match match in matches)
        {
            var value = match.Groups["value"].Value.Trim();
            if (value.Length > 0)
            {
                values.Add(value);
            }
        }

        return values;
    }
}
