static class FileLogger
{
    public static void Log(string message)
    {
        File.AppendAllText("log.txt", $"[{DateTime.Now}]   {message}\n");
    }
}