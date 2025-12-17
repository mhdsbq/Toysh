using System.Diagnostics;

class ExternalCommand(string name, string type) : ICommand
{
    public string Name { get; } = name;

    public string Type { get; } = type;

    public async Task ExecuteAsync(string[] args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = Name,
            Arguments = string.Join(' ', args),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var proc = Process.Start(psi);
        Console.Write(proc!.StandardOutput.ReadToEnd());
        proc.WaitForExit();
    }
}