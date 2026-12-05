using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day05Tests : DayTestBase<Day05>
{
    [Theory]
    [InlineData("0", "", "0")]
    [InlineData("0", "[3]", "3")]
    [InlineData("0", "[3][3]", "33")]
    [InlineData("4444", "[3]", "4444")]
    [InlineData("0", "[*11]", "0")]
    [InlineData("123", "[*11]", "1353")]
    [InlineData("118", "[/7]", "16")]
    [InlineData("118", "[/7][/7]", "2")]
    [InlineData("101", "[1->8]", "808")]
    [InlineData("0", "[0->8]", "8")]
    [InlineData("123", "[oct]", "173")]
    [InlineData("123", "[oct][oct]", "255")]
    [InlineData("26", "[bksp]", "2")]
    [InlineData("26", "[bksp][bksp]", "0")]
    [InlineData("0","[9][oct][bksp]", "1")]
    public void Calculate(string start,string formula, string expected) => Assert.Equal(expected, Day05.CalculateFormula(start, formula));

    [Fact]
    public void Part1_Example() => Assert.Equal("4268", Part1(Example));

    [Fact]
    public void Part2_Example() => Assert.Equal("35332647", Part2(Example));
}
