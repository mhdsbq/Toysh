class Type(CommandRegistry _registry) : ICommand
{
    public string Name => "type";

    string ICommand.Type => CommandType.Builtin;

    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        var commandName = args.FirstOrDefault(string.Empty);
        var command = _registry.Resolve(commandName);
        if (command is null)
        {
            await context.Error.WriteStringAsync($"{commandName}: not found");
            return;
        }

        if (command.Type is CommandType.Builtin)
        {
            await context.Output.WriteStringAsync($"{command.Name} is a shell {command.Type}");
            return;
        }

        await context.Output.WriteStringAsync($"{command.Name} is {command.Type}");
    }
}