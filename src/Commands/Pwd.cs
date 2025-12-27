class Pwd : ICommand
{
    public string Name => "pwd";

    public string Type => CommandType.Builtin;

    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        await context.Output.WriteStringAsync(Directory.GetCurrentDirectory());
    }
}