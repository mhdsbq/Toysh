
class History(HistoryStore historyStore) : ICommand
{
    public string Name => "history";

    public string Type => CommandType.Builtin;
    public async Task ExecuteAsync(string[] args, CommandContext context)
    {
        var history = historyStore.Get();
        for(var i = 0; i< history.Count; i++)
        {
            await context.Output.WriteStringAsync($" {i+1}  {history[i]}");
        }
        
    }
}