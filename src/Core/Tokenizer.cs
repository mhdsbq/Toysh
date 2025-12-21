static class Tokenizer
{

    // Tokenize at non quoted whitespace.
    public static string[] Tokenize(string cmdLn)
    {
        var res = new List<string>();

        var token = string.Empty;
        var quote = char.MinValue;
        for (var i = 0; i < cmdLn.Length; i++)
        {
            var ch = cmdLn[i];

            if (ch == ' ')
            {
                // Non Quoted => break / skip
                if (quote is char.MinValue)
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
                    quote = char.MinValue;
                }
                // Start quote
                else if (quote == char.MinValue)
                {
                    quote = ch;
                }
            }

            token += ch;
        }

        if (token != string.Empty)
        {
            res.Add(token);
        }

        return [.. res];
    }
}
