
class Parser
{
    private Token[] tokens = [];
    private int index = 0;

    public AstNode Parse(Token[] tokens)
    {
        this.tokens = tokens;
        index = 0;
        return ParsePipe();
    }

    private AstNode ParsePipe()
    {
        var node = ParseLogical();

        while (Peek() is PipeToken)
        {
            Read<PipeToken>();
            node = new PipeNode(node, ParseLogical());
        }

        return node;
    }

    private AstNode ParseLogical()
    {
        return ParseRedirect();
        // TODO: Implement
    }

    private AstNode ParseRedirect()
    {
        var node = ParseCommand();

        while(Peek() is RedirectToken)
        {
            var redirectToken = Read<RedirectToken>();
            node = new RedirectNode(node, Read<WordToken>().Value, redirectToken.Fd, redirectToken.Append);
        }

        return node;
    }

    private AstNode ParseCommand()
    {
        var command = Read<WordToken>();

        var args = new List<string>();
        while (Peek() is WordToken)
            args.Add(Read<WordToken>().Value);

        return new CommandNode(command.Value, [.. args]);
    }

    private Token Peek() => tokens[index];
    private Token Read() => tokens[index++];
    private T Read<T>() where T : Token
    {
        if (Read() is T token)
            return token;

        throw new Exception("Unexpected Token");
    }
}