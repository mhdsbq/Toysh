
using System.Text;

class AutoCompleter
{
    private readonly CommandRegistry _registry;
    public AutoCompleter(CommandRegistry registry)
    {
        _registry = registry;
    }

    public void AutoComplete(StringBuilder inputBuffer, ConsoleKey prevKey)
    {
        var input = inputBuffer.ToString();
        var (commands, commonPrefix) = _registry.Search(input);

        if (commands.Length is 0)
        {
            Console.Write('\a');
            return;
        }

        if (commands.Length > 1)
        {
            // Autocomplete common prefix
            var prefixDiff = commonPrefix[input.Length..];
            if (prefixDiff.Length > 0)
            {
                inputBuffer.Append(prefixDiff);
                Console.Write(prefixDiff);
                return;
            }

            // No common prefix and first tab key
            if (prevKey is not ConsoleKey.Tab)
            {
                Console.Write('\a');
                return;
            }

            // Show options.
            var suggestions = string.Join("  ", commands.Select(c => c.Name));
            Console.WriteLine();
            Console.WriteLine(suggestions);
            Console.Write($"$ {input}");
            return;
        }

        // Auto-complete
        var cmd = commands[0].Name;
        var diff = cmd[input.Length..] + " ";
        inputBuffer.Append(diff);
        Console.Write(diff);
    }

}