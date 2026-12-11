using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day11Tests : DayTestBase<Day11>
{

    [Theory]
    [InlineData("2026", "acc = acc + 0")]
    [InlineData("2027", "acc = acc + 1")]
    [InlineData("26", "acc = acc + -2000")]
    [InlineData("1", "acc = 2027 - acc")]
    [InlineData("-2027", "acc = -1 - acc")]
    [InlineData("2026", "acc = acc + 1 if acc > 2026")]
    [InlineData("2027", "acc = acc + 1 if acc > 2020")]
    [InlineData("2026", "acc = acc + 1 if acc < 2026")]
    [InlineData("2027", "acc = acc + 1 if acc < 2030")]
    [InlineData("2026", "acc = 2027 - acc if acc > 2026")]
    [InlineData("1", "acc = 2027 - acc if acc > 2020")]
    [InlineData("2026", "acc = 2027 - acc if acc  < 2026")]
    [InlineData("1", "acc = 2027 - acc if acc < 2030")]
    public void Part1_InstructionTest(string expected, string instruction) => Assert.Equal(expected, Part1(instruction));

    [Fact]
    public void Part1_Example() => Assert.Equal("3545", Part1(Example));

    [Fact]
    public void Part2_Example() => Assert.Equal("40", Part2(Example));
}
