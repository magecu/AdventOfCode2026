using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day07Tests : DayTestBase<Day07>
{
    [Theory]
    [InlineData("A is at 10606,13707", "A","10606,13707")]
    [InlineData("A is at 10606,13707\nB is +17,-161 from A", "B", "10623,13546")]
    public void Part1_CalcPosition(string input, string point, string expected) => Assert.Equal(expected, Day07.CalcPositions(input)[point].ToString());

    [Fact]
    public void Part1_Example() => Assert.Equal("10185,13797", Part1(Example));

    [Fact]
    public void Part2_Example() => Assert.Equal("TODO", Part2(Example));
}
