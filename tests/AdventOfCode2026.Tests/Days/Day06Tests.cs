using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day06Tests : DayTestBase<Day06>
{
    [Theory]
    [InlineData("5-7,6,2", "5", "7,6,2")]
    [InlineData("5-7,6,2", "6", "5")]
    public void AddNode(string input, string node, string expected) {
        Dictionary<int, Day06.Node> dict = Day06.AddNode(input, new Dictionary<int, Day06.Node>());
        string actual = string.Join(',', dict[int.Parse(node)].Neighbours.Select(n=>n.Id).OrderDescending().ToList());
        Assert.Equal(expected, actual);
    }
    [Fact]
    public void RemoveGrid()
    {
        var grid = Day06.BuildGrid(Example);
        Day06.RemoveFromNeighbours(grid, grid[5]);
        Assert.True(grid.ContainsKey(5));
        Assert.DoesNotContain(5, grid[6].Neighbours.Select(n=>n.Id));
        Assert.DoesNotContain(5, grid[7].Neighbours.Select(n=>n.Id));
        Assert.DoesNotContain(5, grid[2].Neighbours.Select(n=>n.Id) );
    }

    [Fact]
    public void Part1_GetNodeCount() => Assert.Equal(9, Day06.BuildGrid(Example).Keys.Count);
    [Fact]
    public void Part1_GetSquareSize() => Assert.Equal(3, Day06.SquareSize(Day06.BuildGrid(Example)));
    [Fact]
    public void Part1_Example() => Assert.Equal("6", Part1(Example));

    [Fact]
    public void Part2_Example() => Assert.Equal("TODO", Part2(Example));
}
