public class ExecContext
{
    public Stream Input { get; set; } = new MemoryStream();
    public Stream Output { get; set; } = new MemoryStream();
}

class Executer
{

    private CommandRegistry _registry;
    private ExecContext _context = new();

    public Executer(CommandRegistry registry)
    {
        _registry = registry;
    }

    public async Task<int> Execute(AstNode node)
    {
        _context = new ExecContext();

        var exitCode = node switch
        {
            CommandNode cn => await RunCommandNode(cn),
            RedirectNode rn => RunRedirectNode(rn),
            _ => throw new Exception()
        };

        // Flush stream
        _context.Output.Position = 0;
        using var reader = new StreamReader(_context.Output);
        var output = await reader.ReadToEndAsync();
        if (!string.IsNullOrWhiteSpace(output))
            Console.Write(output);

        return exitCode;
    }

    private async Task<int> RunCommandNode(CommandNode command)
    {
        var cmd = _registry.Resolve(command.Command);
        if (cmd is null)
        {
            Console.WriteLine($"{command.Command}: command not found");
            return 1;
        }

        await cmd.ExecuteAsync(command.Args, _context);
        return 0;
    }

    private int RunRedirectNode(RedirectNode redirect)
    {
        return 0;
    }
}

