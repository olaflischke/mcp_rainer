using System.Runtime.CompilerServices;
using System.Text;

[assembly: InternalsVisibleTo("LogicTest")]

namespace Logic;

/// <summary>
/// Generates secure passwords by concatenating random words from a list of frequent English words.
/// </summary>
public static class PasswordGenerator
{
    /// <summary>
    /// Generates a password by concatenating random words in camelCase format.
    /// </summary>
    /// <param name="minLength">The minimum length of the generated password. Must be between 6 and 1000.</param>
    /// <param name="replaceSpecialCharacters">If true, replaces certain characters with special symbols.</param>
    /// <returns>A generated password that meets the specified criteria.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when minLength is not between 6 and 1000.</exception>
    public static string GeneratePassword(int minLength, bool replaceSpecialCharacters = false)
    {
        ValidateMinLength(minLength);
        
        var selectedWords = SelectRandomWords(minLength);
        var camelCasePassword = ConvertToCamelCase(selectedWords);
        
        if (replaceSpecialCharacters)
        {
            camelCasePassword = ReplaceSpecialCharacters(camelCasePassword);
        }
        
        return camelCasePassword;
    }

    /// <summary>
    /// Validates that the minimum length is within acceptable bounds.
    /// </summary>
    /// <param name="minLength">The minimum length to validate.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when minLength is not between 6 and 1000.</exception>
    internal static void ValidateMinLength(int minLength)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(minLength, 5, nameof(minLength));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minLength, 1000, nameof(minLength));
    }

    /// <summary>
    /// Selects random words from the frequent words list until the minimum length is reached.
    /// Each word is used only once.
    /// </summary>
    /// <param name="minLength">The minimum total length required.</param>
    /// <returns>A list of selected words.</returns>
    internal static List<string> SelectRandomWords(int minLength)
    {
        var availableWords = FrequentWordList.FrequentWords.ToList();
        var selectedWords = new List<string>();
        var currentLength = 0;

        while (currentLength < minLength && availableWords.Count > 0)
        {
            var randomIndex = Random.Shared.Next(availableWords.Count);
            var selectedWord = availableWords[randomIndex];
            
            selectedWords.Add(selectedWord);
            currentLength += selectedWord.Length;
            
            // Remove the word to ensure it's not used again
            availableWords.RemoveAt(randomIndex);
        }

        return selectedWords;
    }

    /// <summary>
    /// Converts a list of words to camelCase format.
    /// </summary>
    /// <param name="words">The words to convert.</param>
    /// <returns>A camelCase string.</returns>
    internal static string ConvertToCamelCase(List<string> words)
    {
        if (words.Count == 0)
        {
            return string.Empty;
        }

        var result = new StringBuilder();
        
        // First word is lowercase
        result.Append(words[0].ToLowerInvariant());
        
        // Subsequent words have first letter capitalized
        for (int i = 1; i < words.Count; i++)
        {
            var word = words[i];
            if (word.Length > 0)
            {
                result.Append(char.ToUpperInvariant(word[0]));
                if (word.Length > 1)
                {
                    result.Append(word.Substring(1).ToLowerInvariant());
                }
            }
        }
        
        return result.ToString();
    }

    /// <summary>
    /// Replaces specific characters with special symbols according to the specification.
    /// </summary>
    /// <param name="password">The password to process.</param>
    /// <returns>The password with special character replacements.</returns>
    internal static string ReplaceSpecialCharacters(string password)
    {
        return password
            .Replace('a', '@').Replace('A', '@')
            .Replace('s', '$').Replace('S', '$')
            .Replace('o', '0').Replace('O', '0')
            .Replace('i', '!').Replace('I', '!')
            .Replace('e', '3').Replace('E', '3')
            .Replace('t', '7').Replace('T', '7');
    }
}