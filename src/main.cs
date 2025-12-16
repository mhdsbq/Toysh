using System.Reflection.Metadata;
using System.Runtime.InteropServices;

class Program
{
    private const string ExitCmd = "exit";
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");
            var cmd = Console.ReadLine();
            if (cmd is ExitCmd)
                break;

            HandleCommand(cmd);
        }
    }

    static void HandleCommand(string? cmd)
    {
        if (cmd is null)
        {
            Console.WriteLine($"{cmd}: command not found");
            return;
        }

        var tokens = cmd.Split(" ");
        var function = tokens[0];
        var args = tokens[1..];

        switch (function)
        {
            case "echo":
                Console.WriteLine(string.Join(" ", args));
                break;
            default:
                Console.WriteLine($"{cmd}: command not found");
                break;
        }


    }
}
