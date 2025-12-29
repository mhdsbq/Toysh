using System.IO.Pipelines;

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

    public async Task<int> Execute(AstNode node, CommandContext? context = default)
    {
        context ??= new CommandContext();

        var exitCode = node switch
        {
            CommandNode cn => await RunCommandNode(cn, context),
            RedirectNode rn => await RunRedirectNode(rn, context),
            PipeNode pn => await RunPipeNode(pn, context),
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

    private async Task<int> RunRedirectNode(RedirectNode redirect, CommandContext context)
    {
        var fileMode = redirect.Append ? FileMode.Append : FileMode.Create;
        var fileStream = new FileStream(redirect.File, fileMode, FileAccess.Write);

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

        return await Execute(redirect.Left, context);
    }

    private async Task<int> RunPipeNode(PipeNode pipeNode, CommandContext inputContext)
    {
        var pipe = new Pipe();
        var leftContext = new CommandContext
        {
            Input = inputContext.Input,
            Output = pipe.Writer.AsStream(),
        };

        var rightContext = new CommandContext
        {
            Input = pipe.Reader.AsStream(),
            Output = inputContext.Output,
            Error = inputContext.Error
        };

        var left = Execute(pipeNode.Left, leftContext).ContinueWith(_ => pipe.Writer.Complete());
        var right = Execute(pipeNode.Right, rightContext);

        await Task.WhenAll(left, right);
        await pipe.Reader.CompleteAsync();
        return 0;
    }
}

