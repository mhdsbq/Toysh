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

        FileLogger.Log($"Executing external command: {Name}");

        var inputTask = context.Input.CopyToAsync(proc.StandardInput.BaseStream)
        .ContinueWith(_ =>
        {
            proc.StandardInput.Close();
            FileLogger.Log($"Finished writing to standard input of: {Name}");
        });


        await Task.WhenAll(
            StreamUtils.PipeBytes(proc.StandardOutput.BaseStream, context.Output),
            StreamUtils.PipeBytes(proc.StandardError.BaseStream, context.Error),
            inputTask
        );

        FileLogger.Log($"Finished piping output and error of: {Name}");

        await proc.WaitForExitAsync();
    }
}