
class History(HistoryStore historyStore) : ICommand
{
    public string Name => "history";

    public string Type => CommandType.Builtin;
    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        var (positional, flags, options) = ArgsParser.Parse(args);

        // Write
        if (flags.Contains("w"))
        {
            if (positional.Length > 0)
            {
                await historyStore.SaveToFileAsync(positional[0]);
                return;
            }

            await historyStore.Save();
            return;
        }

        // Read
        if (flags.Contains("r"))
        {
            if (positional.Length > 0)
            {
                await historyStore.LoadFromFileAsync(positional[0]);
                return;
            }

            await historyStore.Load();
            return;
        }

        // Append
        if (flags.Contains("a"))
        {
            if (positional.Length > 0)
            {
                await historyStore.SaveToFileAsync(positional[0], true);
                return;
            }

            await historyStore.Save();
            return;
        }

        var n = positional.FirstOrDefault("500");
        if (int.TryParse(n, out int last))
        {
            await PrintRangeAsync(context.Output, last);
        }
    }

    private async Task PrintRangeAsync(Stream output, int last)
    {
        var (history, startIndex) = historyStore.Get(last);
        for (var i = 0; i < history.Count; i++)
            await output.WriteStringAsync($" {startIndex + i + 1}  {history[i]}");
    }
}