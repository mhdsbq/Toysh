
class History(HistoryStore historyStore) : ICommand
{
    public string Name => "history";

    public string Type => CommandType.Builtin;
    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        var n = args.FirstOrDefault("500");

        var (history, startIndex) = historyStore.Get(int.Parse(n));
        for (var i = 0; i < history.Count; i++)
        {
            await context.Output.WriteStringAsync($" {startIndex + i + 1}  {history[i]}");
        }

    }
}