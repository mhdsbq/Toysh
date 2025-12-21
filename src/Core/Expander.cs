static class Expander
{
    // Substitute non quoted expansions
    // Remove quoted.
    public static string[] Expand(string[] tokens)
    {
        return [.. tokens.Select(RemoveQuote)];
    }

    public static string RemoveQuote(string token)
    {
        return token.Trim('\'').Replace("''", "").Trim('\"').Replace("\"\"", "");
    }
}