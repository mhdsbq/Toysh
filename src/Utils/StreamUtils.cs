using System.Text;

public static class StreamUtils
{
    public static async Task WriteStringAsync(this Stream stream, string s)
    {
        var buffer = Encoding.UTF8.GetBytes(s + '\n');
        await stream.WriteAsync(buffer);
        await stream.FlushAsync();
    }

    public static async Task PipeBytes(Stream input, Stream output)
    {
        byte[] buffer = new byte[4096];
        int bytesRead;
        while ((bytesRead = await input.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            await output.WriteAsync(buffer, 0, bytesRead);
            await output.FlushAsync();
        }
    }
}