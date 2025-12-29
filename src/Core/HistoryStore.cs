
class HistoryStore
{

    private readonly List<string> _history = [];

    public void Add(string line)
    {
        _history.Add(line);
    }

    public IReadOnlyList<string> Get()
    {
        return _history.AsReadOnly();
    }

    public void Load() { }

    public void Save() { }
}