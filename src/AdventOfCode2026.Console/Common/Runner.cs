namespace AdventOfCode2026;

public static class Runner
{
    public static void Run(int day, int? part = null)
    {
        var instance = DayRegistry.Create(day);
        var input = InputReader.Input(day);
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine($"Day {day:D2}: Days/Day{day:D2}/input.txt is empty.");
        }

        foreach (var p in part is null ? [1, 2] : new[] { part.Value })
        {
            Console.WriteLine($"Day {day:D2} Part {p}: {Execute(instance, p, input)}");
        }
    }

    // Highest day whose Part1 is implemented; Day00 is the fallback sample.
    public static int FindLatestImplementedDay()
    {
        foreach (var day in DayRegistry.Days.Keys.Reverse())
        {
            if (day == 0)
            {
                continue;
            }

            try
            {
                DayRegistry.Create(day).Part1(InputReader.Example(day));
                return day;
            }
            catch (NotImplementedException)
            {
            }
            catch
            {
                return day;
            }
        }

        return 0;
    }

    private static string Execute(IDay day, int part, string input)
    {
        try
        {
            return part == 1 ? day.Part1(input) : day.Part2(input);
        }
        catch (NotImplementedException)
        {
            return "not implemented";
        }
    }
}
