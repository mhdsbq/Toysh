public record SearchResult(ICommand[] Commands, string CommonPrefix);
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

    public SearchResult Search(string searchTerm)
    {
        // TODO: Implement Trie!

        var commands = _commands.Values
            .Where(cmd => cmd.Name.StartsWith(searchTerm, StringComparison.Ordinal))
            .OrderBy(cmd => cmd.Name)
            .ToArray();

        if (commands.Length is 0)
        {
            return new(commands, string.Empty);
        }

        var commonPrefix = commands[0].Name;
        for (var i = 1; i < commands.Length; i++)
        {
            var j = 0;
            var cmd = commands[i].Name;
            var len = Math.Min(commonPrefix.Length, cmd.Length);
            while (j < len && commonPrefix[j] == cmd[j])
                j++;

            commonPrefix = commonPrefix[..j];
        }

        return new(commands, commonPrefix);
    }

}