using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day07Tests : DayTestBase<Day07>
{
    [Theory]
    [InlineData("A is at 10606,13707", "A", "10606,13707")]
    [InlineData("A is at 10606,13707\r\nB is +17,-161 from A", "B", "10623,13546")]
    public void Part1_CalcPosition(string input, string point, string expected) => Assert.Equal(expected, Day07.CalcPositions(input)[point].ToString());

    [Theory]
    [InlineData("B is +17,-161 from A\nA is at 10606,13707", "B", "10623,13546")]
    [InlineData("B is at 10623,13546\nB is +17,-161 from A", "A", "10606,13707")]
    [InlineData("A is at 0,0\nC is at 4,-6\nB is between A and C", "B", "2,-3")]
    [InlineData("B is at 2,-3\nC is at 4,-6\nB is between A and C", "A", "0,0")]
    [InlineData("B is at 2,-3\nA is at 0,0\nB is between A and C", "C", "4,-6")]
    [InlineData("A is at 0,0\nD is at 6,-9\nB is between A and C\nC is between B and D", "B", "2,-3")]
    [InlineData("A is at 0,0\nE is at 8,-12\nB is between A and C\nD is between C and E\nC is between B and D", "C", "4,-6")]
    [InlineData("C is at 14,4\nB is +2,-3 from A\nB is between A and C", "A", "10,10")]
    [InlineData("B is at 12,7\nC is +4,-6 from A\nB is between A and C", "C", "14,4")]
    [InlineData("A is at 10,10\nD is at 20,-5\nC is +2,-3 from X\nB is between A and X\nC is between B and D", "X", "14,4")]
    [InlineData("A is at 0,0\nB is at 1,-1\nC is between A and B", "C", "1/2,-1/2")]
    [InlineData("A is at 0,0\nD is at 1,-1\nC is +0,+0 from X\nB is between A and X\nC is between B and D", "B", "1/3,-1/3")]
    [InlineData("A is at 2147483648,-2147483649\nB is +1,-1 from A", "B", "2147483649,-2147483650")]
    [InlineData("A is at 1,2\nA is at 1,2", "A", "1,2")]
    [InlineData("A is at 1,2\nB is +0,-0 from A\nB is between A and C", "C", "1,2")]
    public void CalcPositions_SolvesEquationsExactly(string input, string id, string expected)
    {
        var points = Day07.CalcPositions(input);

        Assert.Equal(expected, points[id].ToString());
        Assert.True(points[id].Calculated);
    }

    [Fact]
    public void CalcPositions_LeavesUnderdeterminedPointsUnknown()
    {
        var points = Day07.CalcPositions("A is at 1,2\nG is +0,-0 from H");

        Assert.Equal("1,2", points["A"].ToString());
        Assert.Equal(3, points.Count);
        foreach (var id in new[] { "G", "H" })
        {
            Assert.False(points[id].Calculated);
            Assert.Null(points[id].X);
            Assert.Null(points[id].Y);
        }
    }

    [Theory]
    [InlineData("A is at 1,2\nA is at 1,3")]
    [InlineData("A is at 1,2\nB is at 3,4\nB is +1,+2 from A")]
    [InlineData("A is at 0,0\nB is at 1,1\nC is at 4,4\nB is between A and C")]
    [InlineData("A is +1,+0 from A")]
    public void CalcPositions_RejectsInconsistentConstraints(string input)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Day07.CalcPositions(input));

        Assert.Equal("Inconsistent point constraints.", exception.Message);
    }

    [Theory]
    [InlineData("A is at 1")]
    [InlineData("A is between B")]
    [InlineData("A is west of B")]
    [InlineData(" is at 1,2")]
    [InlineData("A is +1,+2 from ")]
    public void CalcPositions_RejectsMalformedDefinitions(string input) =>
        Assert.Throws<FormatException>(() => Day07.CalcPositions(input));

    [Fact]
    public void CalcPositions_Input()
    {
        var points = Day07.CalcPositions(Input);

        Assert.Equal("18360,14915", points["SHOVEL"].ToString());
        Assert.Equal("16807,12500", points["X"].ToString());
        Assert.Equal("32237/2,24257/2", points["DCRDW"].ToString());
    }

    [Theory]
    [InlineData(1, "A is at 0,0", "Point SHOVEL is not defined.")]
    [InlineData(2, "A is at 0,0", "Point X is not defined.")]
    [InlineData(1, "SHOVEL is +0,+0 from A", "Point SHOVEL is not uniquely determined.")]
    [InlineData(2, "X is +0,+0 from A", "Point X is not uniquely determined.")]
    public void Parts_RejectMissingOrUnderdeterminedTargets(int part, string input, string message)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => part == 1 ? Part1(input) : Part2(input));

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public void Part1_Example() => Assert.Equal("10185,13797", Part1(Example));

    [Fact]
    public void Part2_ExtendedExample() => Assert.Equal("10604,13707", Part2(Example + "\nB is +18,-161 from Y\nY is between X and A"));
    [Fact]
    public void Part2_ExtendedInput() => Assert.Equal("16807,12500", Part2(Input));
}
