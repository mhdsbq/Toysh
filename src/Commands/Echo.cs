

class Echo : ICommand
{
    public string Name => "echo";

    public CommandType Type => CommandType.Builtin;

    public async Task ExecuteAsync(string[] args)
    {
        Console.WriteLine(string.Join(" ", args));
    }
}