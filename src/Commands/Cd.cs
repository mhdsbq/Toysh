class Cd : ICommand
{
    public string Name => "cd";

    public string Type => CommandType.Builtin;

    public async Task ExecuteAsync(string[] args)
    {
        var directory = args.FirstOrDefault(string.Empty);

        if (!Directory.Exists(directory))
        {
            Console.WriteLine($"cd: {directory}: No such file or directory");    
            return;
        }

        Directory.SetCurrentDirectory(directory);
    }
}