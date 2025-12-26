class Expander
{
    public Token[] Expand(Token[] tokens)
    {
        return tokens.Select(t =>
        {
            if (t is WordToken wordToken)
                return new WordToken(ExpandToken(wordToken.Value));
            return t;
        }).ToArray();
    }

    // TODO: Refactor method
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
                if (quote is '\"' && !"$`\\\"".Contains(ch))
                    expanded += '\\';

                expanded += ch;
                escaped = false;
                continue;
            }

            if (ch == '\\' && quote != '\'')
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

            // Perform expansions here.

            expanded += ch;
        }

        return expanded;
    }
}