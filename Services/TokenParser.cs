using System.Text.RegularExpressions;

namespace TokenExtractor.Services;

public static class TokenParser
{
    // Capture everything after token= up to the first semicolon.
    // A line break is a safe fallback if the semicolon is missing.
    // The negative lookbehind avoids matching words such as "mytoken=".
    private static readonly Regex TokenPattern = new(
        @"(?<![A-Za-z0-9_])token\s*=\s*([^;\r\n]+)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled,
        TimeSpan.FromSeconds(2));

    public static IReadOnlyList<string> Extract(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Array.Empty<string>();
        }

        var matches = TokenPattern.Matches(input);
        var tokens = new List<string>(matches.Count);

        foreach (Match match in matches)
        {
            var value = match.Groups[1].Value.Trim();

            if (value.Length > 0)
            {
                tokens.Add(value);
            }
        }

        return tokens;
    }
}
