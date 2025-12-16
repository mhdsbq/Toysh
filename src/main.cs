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
            if(cmd is ExitCmd)
                break;

            HandleCommand(cmd);
        }
    }

    static void HandleCommand(string? cmd)
    {
        switch (cmd)
        {
            default:
                Console.WriteLine($"{cmd}: command not found");
                break;
        }
    }
}
