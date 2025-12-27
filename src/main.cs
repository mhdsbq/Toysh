using System.Text;

class Program
{
    static async Task Main()
    {
        var registry = new CommandRegistry();
        RegisterPathCommands(registry);
        RegisterBuiltinCommands(registry);

        var lexer = new Lexer();
        var expander = new Expander();
        var parser = new Parser();
        var executer = new Executer(registry);

        while (true)
        {
            Console.Write("$ ");

            var input = new StringBuilder();
            while (true)
            {
                var keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                if (keyInfo.Key == ConsoleKey.Tab)
                {
                    var searchRes = registry.Search(input.ToString());
                    if (searchRes.Length == 0)
                    {
                        Console.Write('\a'); // Bell character
                        continue;
                    }
                    if (searchRes.Length > 1)
                        continue;

                    // Auto-complete
                    var cmd = searchRes[0];
                    var diff = cmd.Name[input.Length..] + " ";
                    Console.Write(diff);
                    input.Append(diff);

                    continue;
                }

                input.Append(keyInfo.KeyChar);
                Console.Write(keyInfo.KeyChar);
            }

            var tokens = lexer.Tokenize(input.ToString());
            tokens = expander.Expand(tokens);
            var node = parser.Parse(tokens);

            try
            {
                await executer.Execute(node);
            }
            catch (ExitException)
            {
                return;
            }
        }
    }

    private static void RegisterBuiltinCommands(CommandRegistry registry)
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
        foreach (var file in executableFiles)
        {
            registry.Register(new ExternalCommand(Path.GetFileName(file), file));
        }
    }
}
