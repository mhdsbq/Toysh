public class CommandContext
{
    public Stream Input { get; set; } = new MemoryStream();
    public Stream Output { get; set; } = Console.OpenStandardOutput();
    public Stream Error { get; set; } = Console.OpenStandardError();
}

class Executer
{
    private CommandRegistry _registry;

    public Executer(CommandRegistry registry)
    {
        _registry = registry;
    }

    public async Task<int> Execute(AstNode node)
    {

        var exitCode = node switch
        {
            CommandNode cn => await RunCommandNode(cn),
            RedirectNode rn => await RunRedirectNode(rn),
            PipeNode pn => await RunPipeNode(pn),
            _ => throw new Exception()
        };

        return exitCode;
    }

    private async Task<int> RunCommandNode(CommandNode command, CommandContext? context = default)
    {
        context ??= new CommandContext();

        var cmd = _registry.Resolve(command.Command);
        if (cmd is null)
        {
            await context.Error.WriteStringAsync($"{command.Command}: command not found");
            return 1;
        }

        await cmd.ExecuteAsync(command.Args, context);
        return 0;
    }

    private async Task<int> RunRedirectNode(RedirectNode redirect)
    {
        var fileMode = redirect.Append ? FileMode.Append : FileMode.Create;
        var fileStream = new FileStream(redirect.File, fileMode, FileAccess.Write);

        var context = new CommandContext();
        switch (redirect.Fd)
        {
            case FileDescriptor.Stdin:
                context.Input = fileStream;
                break;
            case FileDescriptor.Stdout:
                context.Output = fileStream;
                break;
            case FileDescriptor.Stderr:
                context.Error = fileStream;
                break;
            default:
                throw new Exception("Invalid file descriptor");
        }

        // Run the command
        if (redirect.Left is CommandNode cmdNode)
        {
            await RunCommandNode(cmdNode, context);
        }
        else if (redirect.Left is RedirectNode redirectNode)
        {
            await RunRedirectNode(redirectNode);
        }
        return 0;
    }

    private async Task<int> RunPipeNode(PipeNode pipe)
    {
        using var ms = new MemoryStream();
        var leftContext = new CommandContext
        {
            Output = ms
        };

        await RunCommandNode((CommandNode)pipe.Left, leftContext);

        ms.Seek(0, SeekOrigin.Begin);

        var rightContext = new CommandContext
        {
            Input = ms,
            Output = Console.OpenStandardOutput(),
            Error = Console.OpenStandardError()
        };

        await RunCommandNode((CommandNode)pipe.Right, rightContext);

        return 0;
    }
}

