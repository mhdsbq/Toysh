using System.Diagnostics;

class Executer
{

    private CommandRegistry _registry;
    private Stream _input;
    private Stream _output;

    public Executer(CommandRegistry registry)
    {
        _registry = registry;
    }

    public async Task<int> Execute(AstNode node)
    {
        _input = new MemoryStream();
        _output = Stream.Null;

        return node switch
        {
            CommandNode cn => await RunCommandNode(cn),
            RedirectNode rn => RunRedirectNode(rn),
            _ => throw new Exception()
        };
    }

    private async Task<int> RunCommandNode(CommandNode command)
    {
        var cmd = _registry.Resolve(command.Command);
        if (cmd is null)
        {
            Console.WriteLine($"{command.Command}: command not found");
            return 1;
        }

        await cmd.ExecuteAsync(command.Args);
        return 0;
    }

    private int RunRedirectNode(RedirectNode redirect)
    {
        return 0;
    }
}