using AdventOfCode2026;

// Selection priority: command-line args > AOC_DAY / AOC_PART env vars (see launchSettings.json) > latest implemented day.
// Usage: dotnet run -- [day] [part]   |   dotnet run -- --interactive
if (args.Contains("--interactive"))
{
    Interactive();
    return;
}

var day = args.Length > 0 ? int.Parse(args[0]) : EnvInt("AOC_DAY") ?? Runner.FindLatestImplementedDay();
var part = args.Length > 1 ? int.Parse(args[1]) : EnvInt("AOC_PART");
Runner.Run(day, part);

static int? EnvInt(string name) =>
    int.TryParse(Environment.GetEnvironmentVariable(name), out var value) ? value : null;

static void Interactive()
{
    while (true)
    {
        Console.Write($"Day [{string.Join(", ", DayRegistry.Days.Keys)}] (empty to quit): ");
        var dayText = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(dayText))
        {
            return;
        }

        Console.Write("Part [1/2, empty = both]: ");
        var partText = Console.ReadLine();

        try
        {
            Runner.Run(int.Parse(dayText), int.TryParse(partText, out var p) ? p : null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
