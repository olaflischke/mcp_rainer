using Logic;

namespace LogicTest;

public class PasswordGeneratorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(-1)]
    public void GeneratePassword_MinLengthTooSmall_ThrowsArgumentOutOfRangeException(int minLength)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => 
            PasswordGenerator.GeneratePassword(minLength));
        Assert.Equal("minLength", exception.ParamName);
    }

    [Fact]
    public void GeneratePassword_MinLengthTooLarge_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        int minLength = 1001;

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => 
            PasswordGenerator.GeneratePassword(minLength));
        Assert.Equal("minLength", exception.ParamName);
    }

    [Theory]
    [InlineData(6)]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(50)]
    [InlineData(100)]
    public void GeneratePassword_ValidMinLength_ReturnsPasswordWithMinimumLength(int minLength)
    {
        // Act
        var password = PasswordGenerator.GeneratePassword(minLength);

        // Assert
        Assert.True(password.Length >= minLength, 
            $"Password length {password.Length} should be at least {minLength}");
    }

    [Fact]
    public void GeneratePassword_WithoutSpecialCharacters_ReturnsCamelCasePassword()
    {
        // Act
        var password = PasswordGenerator.GeneratePassword(10, false);

        // Assert
        Assert.True(char.IsLower(password[0]), "First character should be lowercase");
        Assert.False(password.Contains('@'));
        Assert.False(password.Contains('$'));
        Assert.False(password.Contains('0'));
        Assert.False(password.Contains('!'));
        Assert.False(password.Contains('3'));
        Assert.False(password.Contains('7'));
    }

    [Fact]
    public void GeneratePassword_WithSpecialCharacters_ReplacesCharactersCorrectly()
    {
        // Arrange
        // We need to generate enough passwords to likely encounter the characters to replace
        var passwords = new List<string>();
        for (int i = 0; i < 100; i++)
        {
            passwords.Add(PasswordGenerator.GeneratePassword(50, true));
        }
        var combinedPassword = string.Join("", passwords);

        // Assert - Check that original characters are replaced
        Assert.False(combinedPassword.Contains('a') || combinedPassword.Contains('A'));
        Assert.False(combinedPassword.Contains('s') || combinedPassword.Contains('S'));
        Assert.False(combinedPassword.Contains('o') || combinedPassword.Contains('O'));
        Assert.False(combinedPassword.Contains('i') || combinedPassword.Contains('I'));
        Assert.False(combinedPassword.Contains('e') || combinedPassword.Contains('E'));
        Assert.False(combinedPassword.Contains('t') || combinedPassword.Contains('T'));
    }

    [Fact]
    public void GeneratePassword_MultipleInvocations_GeneratesDifferentPasswords()
    {
        // Act
        var passwords = new HashSet<string>();
        for (int i = 0; i < 20; i++)
        {
            passwords.Add(PasswordGenerator.GeneratePassword(15));
        }

        // Assert
        Assert.True(passwords.Count > 1, "Should generate different passwords");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(1001)]
    public void ValidateMinLength_InvalidLength_ThrowsArgumentOutOfRangeException(int minLength)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => 
            PasswordGenerator.ValidateMinLength(minLength));
    }

    [Theory]
    [InlineData(6)]
    [InlineData(10)]
    [InlineData(100)]
    [InlineData(1000)]
    public void ValidateMinLength_ValidLength_DoesNotThrow(int minLength)
    {
        // Act & Assert
        var exception = Record.Exception(() => PasswordGenerator.ValidateMinLength(minLength));
        Assert.Null(exception);
    }

    [Fact]
    public void SelectRandomWords_ReturnsWordsWithMinimumTotalLength()
    {
        // Arrange
        int minLength = 15;

        // Act
        var words = PasswordGenerator.SelectRandomWords(minLength);

        // Assert
        var totalLength = words.Sum(w => w.Length);
        Assert.True(totalLength >= minLength, 
            $"Total length {totalLength} should be at least {minLength}");
    }

    [Fact]
    public void SelectRandomWords_DoesNotReturnDuplicateWords()
    {
        // Act
        var words = PasswordGenerator.SelectRandomWords(50);

        // Assert
        var distinctWords = words.Distinct().ToList();
        Assert.Equal(words.Count, distinctWords.Count);
    }

    [Fact]
    public void ConvertToCamelCase_EmptyList_ReturnsEmptyString()
    {
        // Act
        var result = PasswordGenerator.ConvertToCamelCase(new List<string>());

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void ConvertToCamelCase_SingleWord_ReturnsLowercaseWord()
    {
        // Arrange
        var words = new List<string> { "HELLO" };

        // Act
        var result = PasswordGenerator.ConvertToCamelCase(words);

        // Assert
        Assert.Equal("hello", result);
    }

    [Fact]
    public void ConvertToCamelCase_MultipleWords_ReturnsCamelCase()
    {
        // Arrange
        var words = new List<string> { "hello", "WORLD", "test" };

        // Act
        var result = PasswordGenerator.ConvertToCamelCase(words);

        // Assert
        Assert.Equal("helloWorldTest", result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("xyz")]
    public void ConvertToCamelCase_WordsWithVariousLengths_HandlesCorrectly(string word)
    {
        // Arrange
        var words = new List<string> { "start", word, "end" };

        // Act
        var result = PasswordGenerator.ConvertToCamelCase(words);

        // Assert
        Assert.StartsWith("start", result);
        Assert.EndsWith("End", result);
    }

    [Fact]
    public void ReplaceSpecialCharacters_ReplacesAllTargetCharacters()
    {
        // Arrange
        string input = "aAsSoOiIeEtT";

        // Act
        var result = PasswordGenerator.ReplaceSpecialCharacters(input);

        // Assert
        Assert.Equal("@@$$00!!3377", result);
    }

    [Fact]
    public void ReplaceSpecialCharacters_LeavesOtherCharactersUnchanged()
    {
        // Arrange
        string input = "bcdfghjklmnpqruvwxyzBCDFGHJKLMNPQRUVWXYZ123456789";

        // Act
        var result = PasswordGenerator.ReplaceSpecialCharacters(input);

        // Assert
        Assert.Equal(input, result);
    }

    [Fact]
    public void ReplaceSpecialCharacters_EmptyString_ReturnsEmptyString()
    {
        // Act
        var result = PasswordGenerator.ReplaceSpecialCharacters("");

        // Assert
        Assert.Equal("", result);
    }
}