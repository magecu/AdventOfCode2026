using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day10Tests : DayTestBase<Day10>
{
    [Fact]
    public void Part1_CountMazes () => Assert.Equal(3, Day10.ExtractMazes(Example).Count);

    [Theory]
    [InlineData(0, 0, 17L)]
    [InlineData(0, 1, 17L)]
    [InlineData(1, 2, 17L)]
    public void Part1_CheckMaze(int mazeId, int robotId, int expectedNodes)=> Assert.Equal(expectedNodes, new Day10.Maze(Day10.ExtractMazes(Example)[mazeId]).RobotDomains[robotId].Count);
    [Theory]
    [InlineData(0, 0, 8)]
    [InlineData(0, 1, 8)]
    [InlineData(0, 2, 12)]
    [InlineData(1, 2, 8)]
    public void Part1_ShortestPath(int mazeId, int robotId, int expectedNodes) => Assert.Equal(expectedNodes, new Day10.Maze(Day10.ExtractMazes(Example)[mazeId]).ShortestPathFromRobotToStation(robotId).Count);
    [Fact]
    public void Part1_CountMazesInput() => Assert.Equal(5, Day10.ExtractMazes(Input).Count);
    [Fact]
    public void Part1_Example() => Assert.Equal("48384", Part1(Example));

    [Theory]
    [InlineData("@.S", "RR")]
    [InlineData(".S\r\n@.", "UR")]
    [InlineData("@#\r\n.S", "DR")]
    [InlineData("@S\r\n..", "R")]
    [InlineData("@.S#@S", "RR")]
    [InlineData("@S#S@", "LR")]
    [InlineData("###", "")]
    public void ShortestBroadcastPath_ReturnsShortestDirections(string input, string expected)
    {
        var maze = new Day10.Maze(input);

        Assert.Equal(expected, maze.ShortestBroadcastPath());
    }

    [Fact]
    public void ShortestBroadcastPath_MissingStationThrows()
    {
        var maze = new Day10.Maze("@#S");

        var exception = Assert.Throws<InvalidOperationException>(() => maze.ShortestBroadcastPath());

        Assert.Equal("Robot 0 has no reachable station.", exception.Message);
    }

    [Fact]
    public void Part2_Example() => Assert.Equal("11424", Part2(Example));
}
