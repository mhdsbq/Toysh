class Echo : ICommand
{
    public string Name => "echo";

    public string Type => CommandType.Builtin;

    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        await context.Output.WriteStringAsync(string.Join(" ", args));
    }
}