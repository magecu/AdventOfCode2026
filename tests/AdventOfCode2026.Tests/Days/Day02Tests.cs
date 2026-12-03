using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day02Tests : DayTestBase<Day02>
{
    [Theory]
    [InlineData("o", "1")]
    [InlineData("ob", "4")]
    [InlineData("obb", "10")]
    [InlineData("obbv", "11")]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void Part1_Example(string input, string expected) => Assert.Equal(expected, Part1(input));

    [Theory]
    [InlineData("ry", 2)]
    [InlineData("yr", 4)]
    [InlineData("ob", 3)]
    [InlineData("ro", 1)]
    public void Distance(string input, int expected) => Assert.Equal(expected, Day02.Distance(input));


    [Fact]
    public void Colors() => Assert.Equal(new HashSet<char> { 'r', 'o', 'y', 'g', 'b', 'v' }, Day02.Colors());

    [Theory]
    [InlineData('r', "rvbgyo")]
    [InlineData('y', "yorvbg")]
    public void MaxDistancePattern(char input, string expected) => Assert.Equal(expected, Day02.MaxDistancePattern(input));

    [Theory]
    [InlineData("vrvbvg", "b1,g1,r1,v3")]
    public void ColorNumbers(string input, string expected) => Assert.Equal(expected, Day02.LetterCount(input).ToList().OrderBy(kv => kv.Key).Select(kv => $"{kv.Key}{kv.Value}").Aggregate((a, b) => $"{a},{b}"));



    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("ybyb", "20")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    
    public void Part2_Example(string input, string expected) => Assert.Equal(expected, Part2(input));
}
