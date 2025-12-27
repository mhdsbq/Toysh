using System.Text;

public static class StreamExt
{
    public static async Task WriteStringAsync(this Stream stream, string s)
    {
        var buffer = Encoding.UTF8.GetBytes(s + '\n');
        await stream.WriteAsync(buffer);
        await stream.FlushAsync();
    }
}