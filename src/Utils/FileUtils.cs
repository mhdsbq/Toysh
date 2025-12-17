static class FileUtils
{
    public static string[] GetExecutableFiles(string directory)
    {
        if (!Directory.Exists(directory))
        {
            return [];
        }

        var files = Directory.GetFiles(directory);
        return [.. files.Where(IsExecutable)];
    }

    public static bool IsExecutable(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            return path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
        }

        try
        {
            var mode = File.GetUnixFileMode(path);
            bool canExec =
                (mode & UnixFileMode.UserExecute) != 0 ||
                (mode & UnixFileMode.GroupExecute) != 0 ||
                (mode & UnixFileMode.OtherExecute) != 0;

            return canExec;
        }
        catch
        {
            return false;
        }
    }
}