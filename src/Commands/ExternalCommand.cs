using System.Diagnostics;

class ExternalCommand(string name, string type) : ICommand
{
    public string Name { get; } = name;

    public string Type { get; } = type;

    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        var psi = new ProcessStartInfo
        {
            FileName = Name,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        foreach (var arg in args)
        {
            psi.ArgumentList.Add(arg);
        }

        using var proc = Process.Start(psi)!;

        await context.Input.CopyToAsync(proc.StandardInput.BaseStream);
        proc.StandardInput.Close();

        using var writer = new StreamWriter(context.Output, leaveOpen: true) { AutoFlush = true };
        using var errorWriter = new StreamWriter(context.Error, leaveOpen: true) { AutoFlush = true };

        await proc.StandardOutput.BaseStream.CopyToAsync(writer.BaseStream);
        await proc.StandardError.BaseStream.CopyToAsync(errorWriter.BaseStream);

        await proc.WaitForExitAsync();
    }
}