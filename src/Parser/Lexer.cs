using System.Text;

class Lexer
{
    private readonly StringBuilder token = new();
    private readonly List<Token> tokens = [];
    private char quote = '\0';
    private bool escaped = false;
    private string input = string.Empty;
    private int index = 0;
    private int startIndex = 0;

    public Token[] Tokenize(string input)
    {
        Reset(input);

        while (index < input.Length)
        {
            var ch = Peek();
            if (escaped)
            {
                token.Append(Read());
                escaped = false;
                continue;
            }

            if (ch is '\\')
            {
                escaped = true;
                token.Append(Read());
                continue;
            }

            if (IsQuoted())
            {
                if (quote == ch)
                {
                    quote = '\0';
                }

                token.Append(Read());
                continue;
            }

            if (ch is '\'' or '\"')
            {
                quote = ch;
                token.Append(Read());
                continue;
            }

            if (ch is ' ' or '\t')
            {
                if (token.Length > 0)
                    AddToken();

                Read();
                continue;
            }

            if ("<>|&".Contains(ch))
            {
                var tok = ch switch
                {
                    '>' or '<' => TokenizeRedirection(),
                    '|' => TokenizePipe(),
                    '&' => throw new NotImplementedException(),
                    _ => throw new InvalidOperationException()
                };

                AddToken(tok);
                continue;
            }

            token.Append(Read());
        }

        if (token.Length > 0)
            AddToken();

        return [.. tokens, new EofToken()];
    }

    private Token TokenizeRedirection()
    {
        if (token.Length > 0 && token.ToString() is not "1" and not "2")
        {
            AddToken();
        }

        if (Peek() is '>')
        {
            var fd = PeekPrev() switch
            {
                '1' => FileDescriptor.Stdout,
                '2' => FileDescriptor.Stderr,
                _ => FileDescriptor.Stdout
            };

            var append = PeekNext() is '>';
            if (append) Read();

            Read();
            return new RedirectToken(fd, append);
        }

        if (Peek() is '<')
        {
            throw new NotImplementedException();
        }

        throw new InvalidOperationException();
    }

    public Token TokenizePipe()
    {
        if (token.Length > 0)
            AddToken();

        Read();
        return new PipeToken();
    }

    private void AddToken(Token? tok = null)
    {
        tokens.Add(tok ?? new WordToken(token.ToString()));
        token.Clear();
        startIndex = index;
    }

    private char Peek() => input[index];
    private char PeekNext() => index + 1 < input.Length ? input[index + 1] : '\0';
    private char PeekPrev() => index > 0 && index > startIndex ? input[index - 1] : '\0';
    private char Read() => input[index++];

    private bool IsQuoted() => quote != '\0';

    private void Reset(string input)
    {
        token.Clear();
        tokens.Clear();
        quote = '\0';
        escaped = false;
        this.input = input;
        index = 0;
    }
}