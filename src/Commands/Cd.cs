class Cd : ICommand
{
    public string Name => "cd";

    public string Type => CommandType.Builtin;

    // TODO: move to expander
    private const string HomeAbbr = "~";

    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        var directory = args.FirstOrDefault(string.Empty);
        var homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        directory = directory.Replace(HomeAbbr, homeDir);

        if (!Directory.Exists(directory))
        {
            await context.Error.WriteStringAsync($"cd: {directory}: No such file or directory");
            return;
        }

        Directory.SetCurrentDirectory(directory);
    }
}