static class Expander
{
    private static Dictionary<string, string> Expansions => new()
    {
        { "~", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) },
    };

    public static string[] Expand(string[] tokens)
    {
        return [.. tokens.Select(ExpandToken)];
    }

    /// Cleanup a token by removing quotes and handling escapes
    /// Expand known patterns (like ~ to home directory): TODO
    private static string ExpandToken(string token)
    {
        var expanded = string.Empty;
        var quote = '\0';
        var escaped = false;
        for (var i = 0; i < token.Length; i++)
        {
            var ch = token[i];

            if (escaped)
            {
                expanded += ch;
                escaped = false;
                continue;
            }

            if (ch == '\\' && quote == '\0')
            {
                escaped = true;
                continue;
            }

            if (ch is '\'' or '\"')
            {
                // End quote
                if (quote == ch)
                {
                    quote = '\0';
                    continue;
                }
                // Start quote
                else if (quote == '\0')
                {
                    quote = ch;
                    continue;
                }
            }

            expanded += ch;
        }

        return expanded;
    }
}