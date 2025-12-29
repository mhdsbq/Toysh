
class History : ICommand
{
    public string Name => "history";

    public string Type => CommandType.Builtin;
    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        return;
    }
}