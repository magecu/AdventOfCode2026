using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

/// <summary>
/// Tests for the shared parsing helpers in <see cref="ParsingExtensions"/>.
/// </summary>
/// <remarks>
/// <c>[Fact]</c> (xUnit) marks a test method that takes no parameters and runs once.
/// <c>Assert.Equal(expected, actual)</c> takes the expected value FIRST, then the actual value.
/// </remarks>
public class ParsingExtensionsTests
{
    /// <summary>Windows line endings and a trailing newline must not produce extra or "\r"-polluted lines.</summary>
    [Fact]
    public void Lines_SplitsOnNewLines_IgnoringTrailingNewLine() =>
        Assert.Equal(["a", "b"], "a\r\nb\r\n".Lines());

    /// <summary>Numbers are pulled out of arbitrary text, including negative ones.</summary>
    [Fact]
    public void Ints_ExtractsNegativeAndPositiveNumbers() =>
        Assert.Equal([1, -2, 30], "x=1, y=-2; z=30".Ints());

    /// <summary>Groups of lines separated by an empty line become separate blocks.</summary>
    [Fact]
    public void Blocks_SplitsOnBlankLines() =>
        Assert.Equal(2, "a\nb\n\nc\n".Blocks().Length);
}

/// <summary>
/// Reference example of the TDD loop for one day. Copy it as <c>DayNNTests</c> and change the type argument.
/// </summary>
/// <remarks>
/// <para>How it works:</para>
/// <list type="bullet">
/// <item><c>DayTestBase&lt;Day00&gt;</c> creates the day under test (<c>Day</c>), derives the day number from the
/// class name, and exposes <c>Example</c> (contents of <c>Days/Day00/example.txt</c>) and <c>Input</c>
/// (<c>input.txt</c>). <c>Part1(...)</c>/<c>Part2(...)</c> are shortcuts that call the day.</item>
/// <item>xUnit creates a NEW instance of the test class per test, so no state leaks between tests.</item>
/// <item>Workflow: 1) put the puzzle's example in <c>example.txt</c>; 2) write a test with the expected answer from
/// the puzzle text and watch it fail (red); 3) implement the day until it passes (green); 4) refactor;
/// 5) only then run against the real <c>input.txt</c> from the console app.</item>
/// <item>For the real days, a stub test uses the placeholder <c>"TODO"</c>; replace it with the answer stated in the puzzle.</item>
/// </list>
/// </remarks>
public class Day00Tests : DayTestBase<Day00>
{
    /// <summary>
    /// Part 1 on the committed example (1, 2, 3): the sum is 6.
    /// <c>[Fact]</c> = a single test without parameters.
    /// </summary>
    [Fact]
    public void Part1_Example() => Assert.Equal("6", Part1(Example));

    /// <summary>Part 2 on the committed example (1, 2, 3): 1 + 4 + 9 = 14.</summary>
    [Fact]
    public void Part2_Example() => Assert.Equal("14", Part2(Example));

    /// <summary>
    /// Edge cases for part 1, one run per <c>[InlineData]</c> row.
    /// <c>[Theory]</c> = a parameterised test; each <c>[InlineData(...)]</c> supplies one set of arguments
    /// (here <c>input</c> and <c>expected</c>) and is reported as its own test case.
    /// Rows: empty input sums to 0; "-1" and "1" cancel out to 0.
    /// </summary>
    /// <param name="input">Raw puzzle text passed to part 1.</param>
    /// <param name="expected">The answer part 1 must return.</param>
    [Theory]
    [InlineData("", "0")]
    [InlineData("-1\n1", "0")]
    public void Part1_EdgeCases(string input, string expected) => Assert.Equal(expected, Part1(input));
}
