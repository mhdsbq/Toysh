class Exit : ICommand
{
    public string Name => "exit";
    
    public CommandType Type => CommandType.Builtin;
    
    public async Task ExecuteAsync(string[] args)
    {
        throw new ExitException();
    }
}