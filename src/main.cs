using System.Runtime.InteropServices;

class Program
{
    static async Task Main()
    {
        var registry = new CommandRegistry();
        RegisterPathCommands(registry);
        RegisterCommands(registry);

        while (true)
        {
            Console.Write("$ ");
            var cmdLn = Console.ReadLine();
            var tokens = Tokenizer.Tokenize(cmdLn!);
            var strTokens = Expander.Expand(tokens);
            var cmdName = strTokens[0];
            var args = strTokens[1..];

            var command = registry.Resolve(cmdName);
            if (command is null)
            {
                Console.WriteLine($"{cmdName}: command not found");
                continue;
            }

            try
            {
                await command.ExecuteAsync(args);
            }
            catch (ExitException)
            {
                return;
            }
            catch
            {
                continue;
            }
        }
    }

    private static void RegisterCommands(CommandRegistry registry)
    {
        registry.Register(new Exit());
        registry.Register(new Echo());
        registry.Register(new Type(registry));
        registry.Register(new Pwd());
        registry.Register(new Cd());
    }

    private static void RegisterPathCommands(CommandRegistry registry)
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        if (path is null or "")
        {
            return;
        }

        var dirs = path.Split(Path.PathSeparator);
        var executableFiles = dirs.SelectMany(FileUtils.GetExecutableFiles);
        foreach(var file in executableFiles)
        {
            registry.Register(new ExternalCommand(Path.GetFileName(file), file));
        }
    }
}
