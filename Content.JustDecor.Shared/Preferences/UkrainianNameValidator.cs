using System.Text.RegularExpressions;

namespace Content.JustDecor.Shared.Preferences;

/// <summary>
/// Shared rules for the Ukrainian content filter.
/// Used to validate character names and to filter chat messages.
/// </summary>
public static class UkrainianNameValidator
{
    public const int MinNameLength = 2;
    public const int MaxNameLength = 32;

    // Ukrainian alphabet, Latin letters (with accents), digits, apostrophe, dot, comma, space and hyphen.
    private static readonly Regex AllowedNameRegex = new(
        @"^[A-Za-z0-9\u00C0-\u00D6\u00D8-\u00F6\u00F8-\u00FF\u0100-\u017FА-ЩЬЮЯҐЄІЇа-щьюяґєії'’.,\s-]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    // Russian-specific characters that Ukrainian does not use.
    private static readonly char[] RussianChars = ['ы', 'Ы', 'ё', 'Ё', 'э', 'Э', 'ъ', 'Ъ'];

    // Banned character combinations.
    private static readonly string[] BannedCombinations = ["ьі"];

    // Banned words (checked case-insensitively).
    private static readonly string[] BannedWords =
    [
        "путин", "путін", "хохли", "хохол", "москаль", "кацап", "русня"
    ];

    /// <summary>
    /// Checks a character name. Returns false and a Fluent key when the name is not allowed.
    /// </summary>
    public static bool IsValidName(string name, out string? reasonKey)
    {
        reasonKey = null;

        if (string.IsNullOrWhiteSpace(name))
        {
            reasonKey = "name-validation-too-short";
            return false;
        }

        var trimmedName = name.Trim();

        if (trimmedName.Length < MinNameLength)
        {
            reasonKey = "name-validation-too-short";
            return false;
        }

        if (trimmedName.Length > MaxNameLength)
        {
            reasonKey = "name-validation-too-long";
            return false;
        }

        if (ContainsRussianCharacters(trimmedName))
        {
            reasonKey = "name-validation-russian-characters";
            return false;
        }

        if (ContainsBannedCombinations(trimmedName))
        {
            reasonKey = "name-validation-banned-combinations";
            return false;
        }

        if (ContainsBannedWords(trimmedName))
        {
            reasonKey = "name-validation-banned-word";
            return false;
        }

        if (!AllowedNameRegex.IsMatch(trimmedName))
        {
            reasonKey = "name-validation-invalid-characters";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Checks if the text contains any Russian-specific characters.
    /// </summary>
    public static bool ContainsRussianCharacters(string text)
    {
        return text.IndexOfAny(RussianChars) >= 0;
    }

    /// <summary>
    /// Checks if the text contains any banned character combination.
    /// </summary>
    public static bool ContainsBannedCombinations(string text)
    {
        foreach (var combination in BannedCombinations)
        {
            if (text.Contains(combination, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Checks if the text contains any banned word.
    /// </summary>
    public static bool ContainsBannedWords(string text)
    {
        return TryFindBannedWord(text, out _);
    }

    /// <summary>
    /// Finds the first banned word in the text.
    /// </summary>
    public static bool TryFindBannedWord(string text, out string word)
    {
        foreach (var bannedWord in BannedWords)
        {
            if (!text.Contains(bannedWord, StringComparison.OrdinalIgnoreCase))
                continue;

            word = bannedWord;
            return true;
        }

        word = string.Empty;
        return false;
    }

    /// <summary>
    /// Checks if the content (a name or a chat message) contains any banned content.
    /// </summary>
    public static bool ContainsBannedContent(string content)
    {
        return ContainsRussianCharacters(content) ||
               ContainsBannedCombinations(content) ||
               ContainsBannedWords(content);
    }
}
