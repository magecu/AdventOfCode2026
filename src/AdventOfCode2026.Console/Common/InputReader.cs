namespace AdventOfCode2026;

public static class InputReader
{
    public static string Input(int day) => Read(day, "input.txt");

    public static string Example(int day) => Read(day, "example.txt");

    public static string Read(int day, string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Days", $"Day{day:D2}", fileName);
        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }
}
