record HistorySegment(IReadOnlyList<string> History, int StartIndex);

class HistoryStore
{

    private readonly List<string> _history = [];
    private int cursor = 0;
    private int appendCursor = 0;

    public void Add(string line)
    {
        _history.Add(line);
        cursor = _history.Count;
    }

    public HistorySegment Get(int last = 500)
    {
        var start = Math.Max(0, _history.Count - last);
        var history = _history[start..].AsReadOnly();
        return new HistorySegment(history, start);
    }

    public string? Next()
    {
        return cursor < _history.Count - 1 ? _history[++cursor] : null;
    }

    public string? Previous()
    {
        return cursor > 0 ? _history[--cursor] : null;
    }

    public void Load() { }

    public void Save() { }

    public async Task LoadFromFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
            return;

        using var reader = new StreamReader(filePath);
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (line is null or "")
                continue;

            Add(line);
        }
    }

    public async Task SaveToFileAsync(string filePath, bool append = false)
    {
        if (append)
        {
            await File.AppendAllLinesAsync(filePath, _history[appendCursor..]);
            appendCursor = _history.Count;
            return;
        }

        await File.WriteAllLinesAsync(filePath, _history);
    }
}