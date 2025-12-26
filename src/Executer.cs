public class ExecContext
{
    public Stream Input { get; set; } = new MemoryStream();
    public Stream Output { get; set; } = new MemoryStream();
    public Stream Error { get; set; } = new MemoryStream();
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
            RedirectNode rn => await RunRedirectNode(rn),
            _ => throw new Exception()
        };

        // Flush Output stream
        _context.Output.Position = 0;
        if(_context.Output is MemoryStream ms && ms.Length > 0)
        {
            using var reader = new StreamReader(_context.Output);
            var output = await reader.ReadToEndAsync();
            if (!string.IsNullOrWhiteSpace(output))
                Console.Write(output);
        }
        
        // Flush Error stream
        _context.Error.Position = 0;
        using var errReader = new StreamReader(_context.Error);
        var error = await errReader.ReadToEndAsync();
        if (!string.IsNullOrWhiteSpace(error))
            Console.Error.Write(error);

        return exitCode;
    }

    private async Task<int> RunCommandNode(CommandNode command)
    {
        var cmd = _registry.Resolve(command.Command);
        if (cmd is null)
        {
            await _context.Error.WriteStringAsync($"{command.Command}: command not found");
            return 1;
        }

        await cmd.ExecuteAsync(command.Args, _context);
        return 0;
    }

    private async Task<int> RunRedirectNode(RedirectNode redirect)
    {
        // Map the streams to file
        var fileMode = redirect.Append ? FileMode.Append : FileMode.Create;
        var fileStream = new FileStream(redirect.File, fileMode, FileAccess.Write);
        if (redirect.Fd == FileDescriptor.Stdin)
        {
            _context.Input = fileStream;
        }
        else if (redirect.Fd == FileDescriptor.Stdout)
        {
            _context.Output = fileStream;
        }

        // Run the command
        if(redirect.Left is CommandNode cmdNode)
        {
            await RunCommandNode(cmdNode);
        }
        else if(redirect.Left is RedirectNode redirectNode)
        {
            await RunRedirectNode(redirectNode);
        }
        return 0;
    }
}

