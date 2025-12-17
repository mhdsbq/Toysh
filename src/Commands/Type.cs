using Microsoft.Win32;

class Type(CommandRegistry _registry) : ICommand
{
    public string Name => "type";

    string ICommand.Type => CommandType.Builtin;

    public async Task ExecuteAsync(string[] args)
    {
        var commandName = args.FirstOrDefault(string.Empty);
        var command = _registry.Resolve(commandName);
        if (command is null)
        {
            Console.WriteLine($"{commandName}: not found");
            return;
        }

        if (command.Type is CommandType.Builtin)
        {
            Console.WriteLine($"{command.Name} is a shell {command.Type}");
            return;
        }

        Console.WriteLine($"{command.Name} is {command.Type}");
    }
}