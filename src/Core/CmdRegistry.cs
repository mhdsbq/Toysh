using System.Collections.Immutable;

public class CommandRegistry
{
    private readonly Dictionary<string, ICommand> _commands = new();
    public IReadOnlyDictionary<string, ICommand> Commands => _commands;

    public void Register(ICommand command)
    {
        _commands[command.Name] = command;
    }

    public ICommand? Resolve(string name)
    {
        _commands.TryGetValue(name, out var command);
        return command;
    }

    public ICommand[] Search(string searchTerm)
    {
        return _commands.Values
            .Where(cmd => cmd.Name.StartsWith(searchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderBy(cmd => cmd.Name)
            .ToArray();
    }

}