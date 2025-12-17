
public interface ICommand
{
    public string Name { get; }

    public CommandType Type { get; }

    public Task ExecuteAsync(string[] args);
}