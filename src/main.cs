class Program
{
    static async Task Main()
    {
        var historyFile = Environment.GetEnvironmentVariable("HISTFILE") ?? "h";

        var registry = new CommandRegistry();
        var historyStore = new HistoryStore(historyFile);
        var autoCompleter = new AutoCompleter(registry);
        var lineEditor = new LineEditor(autoCompleter, historyStore);
        var lexer = new Lexer();
        var expander = new Expander();
        var parser = new Parser();
        var executer = new Executer(registry);

        RegisterPathCommands(registry);
        RegisterBuiltinCommands(registry, historyStore);
        await historyStore.Load();

        while (true)
        {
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
                await historyStore.Save();
                return;
            }
        }
    }

    private static void RegisterBuiltinCommands(CommandRegistry registry, HistoryStore historyStore)
    {
        registry.Register(new Exit());
        registry.Register(new Echo());
        registry.Register(new Type(registry));
        registry.Register(new Pwd());
        registry.Register(new Cd());
        registry.Register(new History(historyStore));
    }

    private static void RegisterPathCommands(CommandRegistry registry)
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        if (path is null or "")
            return;

        var dirs = path.Split(Path.PathSeparator);
        var executableFiles = dirs.SelectMany(FileUtils.GetExecutableFiles);
        foreach (var file in executableFiles)
        {
            registry.Register(new ExternalCommand(Path.GetFileName(file), file));
        }
    }
}
