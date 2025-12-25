class Exit : ICommand
{
    public string Name => "exit";
    
    public string Type => CommandType.Builtin;
    
    public async Task ExecuteAsync(string[] args, ExecContext context)
    {
        throw new ExitException();
    }
}