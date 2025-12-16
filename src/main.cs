class Program
{
    static void Main()
    {
        Console.Write("$ ");
        var cmd = Console.ReadLine();
        switch (cmd)
        {   
            default:
                Console.WriteLine($"{cmd}: command not found");
                break;
        }
    }
}
