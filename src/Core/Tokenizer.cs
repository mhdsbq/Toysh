static class Tokenizer
{
    // Tokenizes the command line into tokens considering quotes and escape characters.
    public static string[] Tokenize(string cmdLn)
    {
        var res = new List<string>();

        var token = string.Empty;
        var quote = '\0';
        var escaped = false;
        for (var i = 0; i < cmdLn.Length; i++)
        {
            var ch = cmdLn[i];

            if (escaped)
            {
                token += ch;
                escaped = false;
                continue;
            }

            if (ch is ' ' or '\t')
            {
                // Non quoted & non escaped => break / skip
                if (quote is '\0')
                {
                    if (token.Length > 0)
                    {
                        res.Add(token);
                        token = string.Empty;
                    }
                    continue;
                }
            }

            if (ch is '\'' or '\"')
            {
                // End quote
                if (quote == ch)
                {
                    quote = '\0';
                }
                // Start quote
                else if (quote == '\0')
                {
                    quote = ch;
                }
            }

            escaped = ch == '\\';
            token += ch;
        }

        if (token.Length > 0)
        {
            res.Add(token);
        }

        return [.. res];
    }
}
