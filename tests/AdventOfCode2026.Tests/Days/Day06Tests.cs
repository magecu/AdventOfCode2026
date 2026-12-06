using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day06Tests : DayTestBase<Day06>
{
    #region Part1
    [Theory]
    [InlineData("5-7,6,2", "5", "7,6,2")]
    [InlineData("5-7,6,2", "6", "5")]
    public void AddNode(string input, string node, string expected)
    {
        Dictionary<int, Day06.Node> dict = Day06.AddNode(input, new Dictionary<int, Day06.Node>());
        string actual = string.Join(',', dict[int.Parse(node)].Neighbours.Select(n => n.Id).OrderDescending().ToList());
        Assert.Equal(expected, actual);
    }
    [Fact]
    public void RemoveGrid()
    {
        var grid = Day06.BuildGrid(Example);
        Day06.RemoveFromNeighbours(grid, grid[5]);
        Assert.True(grid.ContainsKey(5));
        Assert.DoesNotContain(5, grid[6].Neighbours.Select(n => n.Id));
        Assert.DoesNotContain(5, grid[7].Neighbours.Select(n => n.Id));
        Assert.DoesNotContain(5, grid[2].Neighbours.Select(n => n.Id));
    }

    [Fact]
    public void Part1_GetNodeCount() => Assert.Equal(9, Day06.BuildGrid(Example).Keys.Count);
    [Fact]
    public void Part1_GetSquareSize() => Assert.Equal(3, Day06.SquareSize(Day06.BuildGrid(Example)));
    [Fact]
    public void Part1_InputCorners() => Assert.Equal(4, Day06.BuildGrid(Input).Count(kvp => kvp.Value.Neighbours.Count == 2));
    [Fact]
    public void Part1_Example() => Assert.Equal("6", Part1(Example));
    [Fact]
    public void Part1_Input() => Assert.Equal("1365", Part1(Input));
    [Fact]
    public void CalcSqare_TwoByTwo_PlacesEachNodeOnce()
    {
        var grid = Day06.BuildGrid("1-2,3\n2-4\n3-4");
        var square = Day06.CalcSqare(grid);

        Assert.Same(grid[1], square[0, 0]);
        Assert.Same(grid[2], square[0, 1]);
        Assert.Same(grid[3], square[1, 0]);
        Assert.Same(grid[4], square[1, 1]);
        Assert.Equal((1, 1), Day06.GetPosition(grid, 4));
    }
    #endregion

    #region Part2

    [Theory]
    [InlineData(2, 0, 0)]
    [InlineData(5, 0, 1)]
    [InlineData(3, 2, 2)]
    public void GetPosition(int nodeid, int expectedRow, int expectedColumn)
    {
        var grid = Day06.BuildGrid(Example);
        var square = Day06.CalcSqare(grid);
        (int row, int column) = Day06.GetPosition(grid, nodeid);
        Assert.Equal((expectedRow, expectedColumn), (row, column));
    }

    [Theory]
    [InlineData(10, 21, 12, 20, 11, 22)]
    [InlineData(11, 20, 10, 18, 12, 19)]
    [InlineData(10, 19, 8, 20, 9, 18)]
    [InlineData(9, 20, 10, 22, 8, 21)]
    [InlineData(10, 19, 12, 20, 11, 18)]
    [InlineData(9, 20, 10, 18, 8, 19)]
    [InlineData(10, 21, 8, 20, 9, 22)]
    [InlineData(11, 20, 10, 22, 12, 21)]
    public void RotateFlipSquareToMatch_AllOrientations(
        int secondRow, int secondColumn, int thirdRow, int thirdColumn, int fourthRow, int fourthColumn)
    {
        var grid = new Dictionary<int, Day06.Node>
        {
            [1] = new(1, 3, 4),
            [2] = new(2, 3, 5),
            [3] = new(3, 5, 4),
            [4] = new(4, 4, 6)
        };
        var fixedNodes = new List<Day06.Node>
        {
            new(2, secondRow, secondColumn), new(1, 10, 20), new(3, thirdRow, thirdColumn)
        };

        Day06.RotateFlipSquareToMatch(grid, fixedNodes);

        Assert.Equal((10, 20), Day06.GetPosition(grid, 1));
        Assert.Equal((secondRow, secondColumn), Day06.GetPosition(grid, 2));
        Assert.Equal((thirdRow, thirdColumn), Day06.GetPosition(grid, 3));
        Assert.Equal((fourthRow, fourthColumn), Day06.GetPosition(grid, 4));
        Assert.Equal((secondRow, secondColumn), (fixedNodes[0].Row, fixedNodes[0].Column));
        Assert.Equal((10, 20), (fixedNodes[1].Row, fixedNodes[1].Column));
        Assert.Equal((thirdRow, thirdColumn), (fixedNodes[2].Row, fixedNodes[2].Column));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-10, -20)]
    [InlineData(10, -20)]
    public void RotateFlipSquareToMatch_IntegerTranslations(int rowOffset, int columnOffset)
    {
        var grid = new Dictionary<int, Day06.Node>
        {
            [1] = new(1, 0, 0),
            [2] = new(2, 0, 1),
            [3] = new(3, 1, 0),
            [4] = new(4, 1, 1)
        };
        var fixedNodes = new List<Day06.Node>
        {
            new(1, rowOffset, columnOffset),
            new(2, rowOffset, columnOffset + 1),
            new(3, rowOffset + 1, columnOffset)
        };

        Day06.RotateFlipSquareToMatch(grid, fixedNodes);

        Assert.Equal((rowOffset, columnOffset), Day06.GetPosition(grid, 1));
        Assert.Equal((rowOffset, columnOffset + 1), Day06.GetPosition(grid, 2));
        Assert.Equal((rowOffset + 1, columnOffset), Day06.GetPosition(grid, 3));
        Assert.Equal((rowOffset + 1, columnOffset + 1), Day06.GetPosition(grid, 4));
    }

    [Fact]
    public void RotateFlipSquareToMatch_InputMatchesFixedNodes()
    {
        var grid = Day06.BuildGrid(Input);
        Day06.CalcSqare(grid);

        Day06.RotateFlipSquareToMatch(grid, Day.FixedNodes);

        foreach (var node in Day.FixedNodes)
        {
            Assert.Equal((node.Row, node.Column), Day06.GetPosition(grid, node.Id));
        }
    }

    [Fact]
    public void Part2_Example()
    {
        this.Day.FixedNodes = new List<Day06.Node> { new(1, 11, 22), new(2, 10, 24), new(3, 12, 22) };
        this.Day.NodeId = 7;
        Assert.Equal("12,24", Part2(Example));
    }
    #endregion
}
