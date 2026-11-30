namespace AdventOfCode2026.Days;

/// <summary>
/// Worked sample day that shows how every day is structured. Copy this file when starting a real day.
/// </summary>
/// <remarks>
/// <para>How a day plugs in:</para>
/// <list type="bullet">
/// <item>The class must be named <c>DayNN</c> (two digits) and implement <see cref="IDay"/>;
/// <see cref="DayRegistry"/> discovers it by reflection, so nothing needs registering.</item>
/// <item>It needs a public parameterless constructor (the default one is fine) because the runner and
/// <c>DayTestBase&lt;TDay&gt;</c> create it with <c>new()</c>.</item>
/// <item>The <c>input</c> argument is the full raw text of a file in this folder: <c>example.txt</c> in tests,
/// <c>input.txt</c> when run from the console. Both are copied to the output directory by the csproj.</item>
/// <item>Answers are returned as <see cref="string"/> so numeric and text answers use the same signature.</item>
/// <item>Throwing <see cref="NotImplementedException"/> marks a part as "not done yet": the runner prints
/// "not implemented" and the "latest day" auto-selection skips the day.</item>
/// </list>
/// <para>This sample: Part 1 sums the numbers in the input, Part 2 sums their squares.</para>
/// </remarks>
public class Day00 : IDay
{
    /// <summary>Solves part 1: the sum of all (possibly negative) integers found in <paramref name="input"/>.</summary>
    /// <param name="input">Raw puzzle text; here one number per line.</param>
    /// <returns>The answer as text.</returns>
    /// <remarks><c>Longs()</c> is a parsing helper (see <see cref="ParsingExtensions"/>) that extracts every integer via regex.</remarks>
    public string Part1(string input) => input.Longs().Sum().ToString();

    /// <summary>Solves part 2: the sum of the squares of all integers in <paramref name="input"/>.</summary>
    /// <param name="input">Raw puzzle text; here one number per line.</param>
    /// <returns>The answer as text.</returns>
    public string Part2(string input) => input.Longs().Sum(n => n * n).ToString();
}
