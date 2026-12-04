using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day04Tests : DayTestBase<Day04>
{
    [Theory]
    [InlineData("rgb", "3")]
    [InlineData("ror", "2")]
    [InlineData("rgbrgbrgbr", "3")]
    [InlineData("?rv", "2")]
    [InlineData("o??v???y", "5")]
    [InlineData("??bg?v??", "4")]
    [InlineData("??b?????", "1")]
    [InlineData("???", "1")]
    public void Part1_MinBarcode(string input, string expected) => Assert.Equal(expected, Day04.MinBarcode(input).ToString());
    [Fact]
    public void Part1_Example() => Assert.Equal("16", Part1(Example));

    [Fact]
    public void Part2_Example() => Assert.Equal("16", Part2(InputReader.Read(4, "example2.txt")));
}
