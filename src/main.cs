using System.Runtime.InteropServices;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");
            var cmd = Console.ReadLine();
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
