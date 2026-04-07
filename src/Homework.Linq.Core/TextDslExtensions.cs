using System.Text.RegularExpressions;

namespace Homework.Linq.Core;

public static partial class TextDslExtensions
{
    [GeneratedRegex(@"\s+")]
    private static partial Regex SpacesRegex();

    public static string OrEmpty(this string? value) => value ?? string.Empty;

    public static string NormalizeSpaces(this string? value) =>
        SpacesRegex().Replace(value.OrEmpty().Trim(), " ");

    public static IEnumerable<string> Words(this string? value) =>
        value.NormalizeSpaces()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.ToLowerInvariant());

    public static string Truncate(this string? value, int max)
    {
        if (max < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(max));
        }

        var text = value.OrEmpty();
        return text.Length <= max ? text : text[..max];
    }

    public static string Capitalize(this string? value)
    {
        var text = value.NormalizeSpaces();
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        if (text.Length == 1)
        {
            return text.ToUpperInvariant();
        }

        return char.ToUpperInvariant(text[0]) + text[1..];
    }

    public static Dictionary<string, int> Frequency(this IEnumerable<string> words) =>
        words.GroupBy(w => w, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

    public static ILookup<char, string> FirstLetterLookup(this IEnumerable<string> words) =>
        words.Where(w => !string.IsNullOrWhiteSpace(w))
             .ToLookup(w => char.ToUpperInvariant(w[0]), w => w, EqualityComparer<char>.Default);

    public static IEnumerable<int> ExtractNumbers(IEnumerable<string> words)
    {
        foreach (var word in words)
        {
            if (int.TryParse(word, out var number))
            {
                yield return number;
            }
        }
    }
}
