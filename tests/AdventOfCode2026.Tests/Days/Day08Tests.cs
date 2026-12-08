using System.Runtime.InteropServices;
using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day08Tests : DayTestBase<Day08>
{

    [Fact]
    public void Part1_CalcPassword() => Assert.Equal("dceacbed", Day08.CalcPassword("abcde", 60,8));    

    [Fact]
    public void Part1_Example() => Assert.Equal("dceacbed", Part1(Example));


    [Theory]
    [InlineData(60, 'd')]
    [InlineData(61, 'c')]
    [InlineData(9, 'e')]
    [InlineData(10, 'd')]
    [InlineData(11, 'c')]
    [InlineData(100000000000060, 'e')]
    [InlineData(100000000000060, 'e')]
    [InlineData(100000000000061, 'd')]
    [InlineData(100000000000067, 'c')]
    public void Part2_CaclcAtIndex(long index, char expected) => Assert.Equal(expected, Day08.CaclcAtIndex("abcde", index));

    [Fact]
    public void Part2_Example() => Assert.Equal("edebcaac", Part2(Example));
}
