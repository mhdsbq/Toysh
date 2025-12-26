using System.Diagnostics;

class ExternalCommand(string name, string type) : ICommand
{
    public string Name { get; } = name;

    public string Type { get; } = type;

    public async Task ExecuteAsync(string[] args, ExecContext context)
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

        await proc.StandardOutput.BaseStream.CopyToAsync(context.Output);
        await proc.StandardError.BaseStream.CopyToAsync(context.Error);
        
        await proc.WaitForExitAsync();
    }
}