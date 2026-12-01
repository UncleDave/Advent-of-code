public static class Helpers
{
    public static Task<string> ReadFileAsync(string filename) =>
        File.ReadAllTextAsync(Path.Join(Directory.GetCurrentDirectory(), filename));

    public static async Task<IReadOnlyList<string>> ReadLinesFromFileAsync(string filename)
    {
        var content = await ReadFileAsync(filename);
        return content.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    }
}
