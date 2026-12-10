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
    public void Part1_ShortestPath(int mazeId, int robotId, int expectedNodes) => Assert.Equal(expectedNodes, new Day10.Maze(Day10.ExtractMazes(Example)[mazeId]).ShortestPathFromRobotToStation(robotId).Length);
    [Fact]
    public void Part1_CountMazesInput() => Assert.Equal(5, Day10.ExtractMazes(Input).Count);
    [Fact]
    public void Part1_Example() => Assert.Equal("48384", Part1(Example));

    [Theory]
    [InlineData("@.S", 0, "RR")]
    [InlineData("S.@", 0, "LL")]
    [InlineData("@\r\n.\r\nS", 0, "DD")]
    [InlineData("S\r\n.\r\n@", 0, "UU")]
    [InlineData(".S\r\n@.", 0, "UR")]
    [InlineData("@#\r\n.S", 0, "DR")]
    [InlineData("@S\r\n..", 0, "R")]
    [InlineData("@S#S@", 1, "L")]
    public void ShortestPathFromRobotToStation_ReturnsShortestDirections(string input, int robotId, string expected)
    {
        var maze = new Day10.Maze(input);

        Assert.Equal(expected, maze.ShortestPathFromRobotToStation(robotId));
    }

    [Fact]
    public void ShortestPathFromRobotToStation_MissingRobotThrows()
    {
        var maze = new Day10.Maze("@S");

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => maze.ShortestPathFromRobotToStation(1));

        Assert.Equal("RobotId", exception.ParamName);
        Assert.Equal(1, exception.ActualValue);
    }

    [Fact]
    public void ShortestPathFromRobotToStation_MissingStationThrows()
    {
        var maze = new Day10.Maze("@#S");

        var exception = Assert.Throws<InvalidOperationException>(() => maze.ShortestPathFromRobotToStation(0));

        Assert.Equal("Robot 0 has no reachable station.", exception.Message);
    }

    [Theory]
    [InlineData("@.S", "RR")]
    [InlineData(".S\r\n@.", "UR")]
    [InlineData("@#\r\n.S", "DR")]
    [InlineData("@S\r\n..", "R")]
    [InlineData("@.S#@S", "RR")]
    [InlineData("@S#@.S", "RR")]
    [InlineData("@S.#@..\r\n######S", "RRDL")]
    [InlineData("###", "")]
    public void ShortestBroadcastPath_ReturnsShortestDirections(string input, string expected)
    {
        var maze = new Day10.Maze(input);

        var path = maze.ShortestBroadcastPath();

        Assert.Equal(expected, path);
        AssertBroadcastReachesStations(maze, input, path);
    }

    [Fact]
    public void ShortestBroadcastPath_NoSimultaneousSolutionThrows()
    {
        var maze = new Day10.Maze("@S#S@");

        var exception = Assert.Throws<InvalidOperationException>(() => maze.ShortestBroadcastPath());

        Assert.Equal("No broadcast path reaches all robot stations.", exception.Message);
    }

    [Fact]
    public void ShortestBroadcastPath_MissingStationThrows()
    {
        var maze = new Day10.Maze("@#S");

        var exception = Assert.Throws<InvalidOperationException>(() => maze.ShortestBroadcastPath());

        Assert.Equal("Robot 0 has no reachable station.", exception.Message);
    }
    [Theory]
    [InlineData(0, 21)]
    [InlineData(1, 16)]
    [InlineData(2, 34)]
    public void Part1_ShortestBroadcastPath(int mazeId, int expectedMoves)
    {
        var input = Day10.ExtractMazes(Example)[mazeId];
        var maze = new Day10.Maze(input);

        var path = maze.ShortestBroadcastPath();

        Assert.Equal(expectedMoves, path.Length);
        AssertBroadcastReachesStations(maze, input, path);
    }

    [Fact]
    public void Part2_Example() => Assert.Equal("11424", Part2(Example));

    private static void AssertBroadcastReachesStations(Day10.Maze maze, string input, string path)
    {
        var rows = input.Split("\r\n");
        var positions = maze.Robots.ToDictionary(pair => pair.Key, pair => (pair.Value.X, pair.Value.Y));
        foreach (var direction in path)
        {
            var (dx, dy) = direction switch
            {
                'U' => (0, -1),
                'D' => (0, 1),
                'L' => (-1, 0),
                'R' => (1, 0),
                _ => throw new InvalidOperationException($"Unknown direction: {direction}")
            };
            foreach (var robotId in maze.Robots.Keys)
            {
                var (x, y) = positions[robotId];
                int nextX = x + dx;
                int nextY = y + dy;
                if (nextY >= 0 && nextY < rows.Length && nextX >= 0 && nextX < rows[nextY].Length
                    && rows[nextY][nextX] is '.' or '@' or 'S')
                {
                    positions[robotId] = (nextX, nextY);
                }
            }
        }

        foreach (var robotId in maze.Robots.Keys)
        {
            var station = maze.Stations[robotId];
            Assert.Equal((station.X, station.Y), positions[robotId]);
        }
    }
}
