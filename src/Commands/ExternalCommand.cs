class ExternalCommand(string name, string type) : ICommand
{
    public string Name { get; } = name;

    public string Type { get; } = type;

    public Task ExecuteAsync(string[] args)
    {
        throw new NotImplementedException();
    }
}