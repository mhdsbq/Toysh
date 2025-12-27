using System.Text;

class LineEditor(AutoCompleter autoCompleter)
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
                    return inputBuffer.ToString();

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