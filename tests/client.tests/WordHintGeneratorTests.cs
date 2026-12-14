using System.Text;
using Draw___Guess.Services;

namespace client.tests;

public class WordHintGeneratorTests
{
    [Theory]
    [InlineData(-5, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    [InlineData(10, 3)]
    public void ClampHintLevel_ClampsToValidRange(int input, int expected)
    {
        Assert.Equal(expected, WordHintGenerator.ClampHintLevel(input));
    }

    [Fact]
    public void GetWordLengths_ReturnsEmpty_ForNullOrWhitespace()
    {
        Assert.Empty(WordHintGenerator.GetWordLengths(string.Empty));
        Assert.Empty(WordHintGenerator.GetWordLengths("   \t\n  "));
    }

    [Fact]
    public void GetWordLengths_SplitsMultiWordAndNormalizesUnicode()
    {
        // FormD decomposed "MÈO" should normalize to FormC length 3
        string formD = "CON MÈO".Normalize(NormalizationForm.FormD);
        int[] lengths = WordHintGenerator.GetWordLengths($"  {formD}   ĐEN  ");

        Assert.Equal([3, 3, 3], lengths);
    }

    [Fact]
    public void GenerateHintDisplay_ReturnsEmpty_ForWhitespace()
    {
        Assert.Equal(string.Empty, WordHintGenerator.GenerateHintDisplay("   ", 2));
    }

    [Fact]
    public void GenerateHintDisplay_LevelZero_MasksAllLettersWithExpectedSpacing()
    {
        string hint = WordHintGenerator.GenerateHintDisplay("CON MÈO", 0, new Random(42));
        Assert.Equal("_ _ _   _ _ _", hint);
    }

    [Fact]
    public void GenerateHintDisplay_SingleLetterWord_NeverRevealsOnlyLetter()
    {
        string hint = WordHintGenerator.GenerateHintDisplay("A", 3, new Random(42));
        Assert.Equal("_", hint);
    }

    [Fact]
    public void GenerateHintDisplay_ShortWord_NeverRevealsAllLetters()
    {
        string hint = WordHintGenerator.GenerateHintDisplay("AB", 3, new Random(42));
        int underscoreCount = hint.Count(c => c == '_');
        Assert.Equal(1, underscoreCount);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    [InlineData(99, 3)]
    public void GenerateHintDisplay_RevealsExpectedNumberOfLetters(int requestedLevel, int expectedRevealed)
    {
        string word = "CON MÈO"; // 6 letters total
        string hint = WordHintGenerator.GenerateHintDisplay(word, requestedLevel, new Random(123));

        int underscores = hint.Count(c => c == '_');
        Assert.Equal(6 - expectedRevealed, underscores);
    }

    [Fact]
    public void GenerateHintDisplay_WithSameSeed_IsDeterministic()
    {
        string first = WordHintGenerator.GenerateHintDisplay("APPLE TREE", 2, new Random(999));
        string second = WordHintGenerator.GenerateHintDisplay("APPLE TREE", 2, new Random(999));

        Assert.Equal(first, second);
    }

    [Fact]
    public void GenerateHintDisplay_SpecialCharactersOnly_MasksFallbackCharacters()
    {
        string hint = WordHintGenerator.GenerateHintDisplay("!@#", 0, new Random(1));
        Assert.Equal("_ _ _", hint);
    }
}
