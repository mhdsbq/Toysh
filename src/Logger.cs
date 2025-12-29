static class FileLogger
{
    public static void Log(string message, string end = "\n", bool showTime = true)
    {
        if (showTime)
        {
            File.AppendAllText("log.txt", $"[{DateTime.Now}]   {message}{end}");
        }
        else
        {
            File.AppendAllText("log.txt", $"{message}{end}");
        }
    }
}