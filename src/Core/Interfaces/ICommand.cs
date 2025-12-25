
public interface ICommand
{
    public string Name { get; }

    public string Type { get; }

    public Task ExecuteAsync(string[] args, ExecContext context);
}