using System.Text;

class LineEditor(AutoCompleter autoCompleter, HistoryStore historyStore)
{
    private const string Prompt = "$ ";

    public string ReadLine()
    {
        Console.Write(Prompt);

        var inputBuffer = new StringBuilder();
        var prevKey = ConsoleKey.None;
        while (true)
        {
            var keyInfo = Console.ReadKey(intercept: true);
            switch (keyInfo.Key)
            {
                case ConsoleKey.Enter:
                    Console.WriteLine();

                    var line = inputBuffer.ToString();
                    historyStore.Add(line);

                    return line;

                case ConsoleKey.Tab:
                    autoCompleter.AutoComplete(inputBuffer, prevKey);
                    break;

                case ConsoleKey.UpArrow:
                    var prev = historyStore.Previous();
                    if (prev is null) break;

                    ClearLine();
                    inputBuffer.Clear();

                    inputBuffer.Append(prev);
                    Console.Write(prev);
                    break;

                case ConsoleKey.DownArrow:
                    var next = historyStore.Next();
                    if (next is null)
                    {
                        ClearLine();
                        break;
                    }

                    ClearLine();
                    inputBuffer.Clear();

                    inputBuffer.Append(next);
                    Console.Write(next);
                    break;

                default:
                    inputBuffer.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                    break;
            }

            prevKey = keyInfo.Key;
        }
    }

    private void ClearLine()
    {
        Console.Write("\r");
        Console.Write("\x1b[2K");
        Console.Write(Prompt);
    }
}