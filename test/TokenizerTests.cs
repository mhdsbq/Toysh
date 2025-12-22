namespace Codecrafters.Shell.Tests;

using Xunit;

public class TokenizerTests
{
    [Fact]
    public void WhenEmptyString_ThenReturnsEmptyArray()
    {
        AssertTokens("", []);
    }

    [Fact]
    public void WhenSingleToken_ThenReturnsSingleToken()
    {
        AssertTokens(
            "hello",
            "hello"
        );
    }

    [Fact]
    public void WhenSpaceSeparated_ThenReturnsMultipleTokens()
    {
        AssertTokens(
            "hello world",
            "hello", "world"
        );
    }

    [Fact]
    public void WhenMultipleSpaces_ThenReturnsMultipleTokens()
    {
        AssertTokens(
            "hello   world",
            "hello", "world"
        );
    }

    [Fact]
    public void WhenSingleQuote_ThenSpacePreserved()
    {
        AssertTokens(
            "'hello   world'",
            "'hello   world'"
        );
    }

    [Fact]
    public void WhenMultipleSingleQuote_MultipleTokens()
    {
        AssertTokens(
            "'h i-1' 'h  i-2' 'h   i-3'",
            "'h i-1'", "'h  i-2'", "'h   i-3'"
        );
    }

    [Fact]
    public void WhenEscapeSpace_ThenSpacePreserved()
    {
        AssertTokens(
            "hello\\   world",
            "hello\\ ", "world"
        );
    }

    [Fact]
    public void WhenEscapeQuote_ThenQuotePreserved()
    {
        AssertTokens(
            "\'\"hello world\"\'",
            "\'\"hello world\"\'"
        );
    }


    private void AssertTokens(string input, params string[] expectedTokens)
    {
        var result = Tokenizer.Tokenize(input);
        Assert.Equal(expectedTokens, result);
    }

}
