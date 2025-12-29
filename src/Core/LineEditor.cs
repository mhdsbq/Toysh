using System.Text;

class LineEditor(AutoCompleter autoCompleter, HistoryStore historyStore)
{
    public string ReadLine()
    {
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

                default:
                    inputBuffer.Append(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                    break;
            }

            prevKey = keyInfo.Key;
        }
    }
}