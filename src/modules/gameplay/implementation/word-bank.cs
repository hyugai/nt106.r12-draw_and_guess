using System.Reflection;
using System.Text;
using contracts.rooms;

namespace gameplay.implementation;

internal static class WordBank
{
    private static readonly Lazy<IReadOnlyList<string>> EnglishWords = new(() => LoadWords("words-en.txt"));
    private static readonly Lazy<IReadOnlyList<string>> VietnameseWords = new(() => LoadWords("words-vi.txt"));

    public static IReadOnlyList<string> GetWords(WordLanguage language)
        => language == WordLanguage.Vietnamese ? VietnameseWords.Value : EnglishWords.Value;

    public static string PickWord(WordLanguage language, ISet<string>? usedWords = null)
    {
        var words = GetWords(language);
        if (words.Count == 0)
            throw new InvalidOperationException($"Word bank for {language} is empty.");

        if (usedWords is null)
            return words[Random.Shared.Next(words.Count)];

        if (usedWords.Count >= words.Count)
            usedWords.Clear();

        const int maxRandomAttempts = 32;
        for (var attempt = 0; attempt < maxRandomAttempts; attempt++)
        {
            var candidate = words[Random.Shared.Next(words.Count)];
            if (usedWords.Add(candidate))
                return candidate;
        }

        var startIndex = Random.Shared.Next(words.Count);
        for (var offset = 0; offset < words.Count; offset++)
        {
            var candidate = words[(startIndex + offset) % words.Count];
            if (usedWords.Add(candidate))
                return candidate;
        }

        var fallback = words[Random.Shared.Next(words.Count)];
        usedWords.Add(fallback);
        return fallback;
    }

    private static IReadOnlyList<string> LoadWords(string fileName)
    {
        var assembly = typeof(WordBank).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith(fileName, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Embedded word bank resource '{fileName}' was not found.");

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Failed to open embedded word bank resource '{resourceName}'.");
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        var unique = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<string>();

        while (reader.ReadLine() is { } rawLine)
        {
            var normalized = NormalizeWord(rawLine);
            if (string.IsNullOrEmpty(normalized))
                continue;

            if (unique.Add(normalized))
                result.Add(normalized);
        }

        if (result.Count == 0)
            throw new InvalidOperationException($"Embedded word bank '{fileName}' contains no valid words.");

        return result.ToArray();
    }

    internal static string NormalizeWord(string value)
        => string.Join(' ', value.Normalize(NormalizationForm.FormC).Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
}
