namespace AdventOfCode2026.Tests;

/// <summary>
/// Base class for per-day tests. Derive with <c>class Day05Tests : DayTestBase&lt;Day05&gt;</c>.
/// </summary>
/// <typeparam name="TDay">The day under test; must be named <c>DayNN</c> and have a parameterless constructor.</typeparam>
public abstract class DayTestBase<TDay> where TDay : IDay, new()
{
    /// <summary>Day number parsed from the type name (<c>Day05</c> gives 5).</summary>
    protected static int DayNumber { get; } = int.Parse(typeof(TDay).Name["Day".Length..]);

    /// <summary>Fresh instance of the day under test (xUnit builds a new test class instance per test).</summary>
    protected TDay Day { get; } = new();

    /// <summary>Contents of <c>Days/DayNN/example.txt</c> (empty string if missing).</summary>
    protected string Example => InputReader.Example(DayNumber);

    /// <summary>Contents of <c>Days/DayNN/input.txt</c>, your personal puzzle input (empty string if missing).</summary>
    protected string Input => InputReader.Input(DayNumber);

    /// <summary>Runs part 1 on the given raw input.</summary>
    protected string Part1(string input) => Day.Part1(input);

    /// <summary>Runs part 2 on the given raw input.</summary>
    protected string Part2(string input) => Day.Part2(input);
}
