record HistorySegment(IReadOnlyList<string> History, int StartIndex);

class HistoryStore
{

    private readonly List<string> _history = [];
    private int cursor = 0;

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
}