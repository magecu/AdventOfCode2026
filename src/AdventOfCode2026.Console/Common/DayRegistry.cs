using System.Reflection;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

public static partial class DayRegistry
{
    public static IReadOnlyDictionary<int, Type> Days { get; } = Discover();

    public static IDay Create(int day) =>
        Days.TryGetValue(day, out var type)
            ? (IDay)Activator.CreateInstance(type)!
            : throw new ArgumentException($"Day {day} is not implemented (no class named Day{day:D2}).");

    private static SortedDictionary<int, Type> Discover()
    {
        var result = new SortedDictionary<int, Type>();
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type is { IsAbstract: false, IsInterface: false } && typeof(IDay).IsAssignableFrom(type))
            {
                var match = DayNameRegex().Match(type.Name);
                if (match.Success)
                {
                    result[int.Parse(match.Groups[1].Value)] = type;
                }
            }
        }

        return result;
    }

    [GeneratedRegex(@"^Day(\d+)$")]
    private static partial Regex DayNameRegex();
}
