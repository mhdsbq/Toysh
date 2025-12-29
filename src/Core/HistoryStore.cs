record HistorySegment(IReadOnlyList<string> History, int StartIndex);

class HistoryStore
{

    private readonly List<string> _history = [];

    public void Add(string line)
    {
        _history.Add(line);
    }

    public HistorySegment Get(int last = 500)
    {
        var start = Math.Max(0, _history.Count - last);
        var history = _history[start..].AsReadOnly();
        return new HistorySegment(history, start);
    }

    public void Load() { }

    public void Save() { }
}