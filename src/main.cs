class Program
{
    static async Task Main()
    {
        var registry = new CommandRegistry();
        RegisterPathCommands(registry);
        RegisterBuiltinCommands(registry);

        var autoCompleter = new AutoCompleter(registry);
        var lineEditor = new LineEditor(autoCompleter);
        var lexer = new Lexer();
        var expander = new Expander();
        var parser = new Parser();
        var executer = new Executer(registry);

        while (true)
        {
            Console.Write("$ ");
            var input = lineEditor.ReadLine();

            var tokens = lexer.Tokenize(input);
            tokens = expander.Expand(tokens);
            var ast = parser.Parse(tokens);

            try
            {
                await executer.Execute(ast);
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
        registry.Register(new History());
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
