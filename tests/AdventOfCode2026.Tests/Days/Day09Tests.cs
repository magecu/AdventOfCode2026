using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day09Tests : DayTestBase<Day09>
{

    private Day09.Point NewPoint(string s) => new Day09.Point(int.Parse(s.Split(',')[0]), int.Parse(s.Split(',')[1]));

    [Theory]
    [InlineData("0,0", 0, 0)]
    [InlineData("1,2", 1, 2)]
    public void NewPoint_CreatesPoint(string s, int x, int y)
    {
        var point = NewPoint(s);
        Assert.Equal(x, point.X);
        Assert.Equal(y, point.Y);
    }

    [Theory]
    [InlineData("0,2", 3L)]
    [InlineData("2,2", 2003L)]
    [InlineData("2,0", 2001L)]
    public void Part1_CalcFactor(string pos, long expected)
    {
        Assert.Equal(expected, Day09.CalcFactor(NewPoint(pos)));
    }

    [Theory]
    [InlineData("0,2", 'F', 15L)]
    [InlineData("0,2", '-', 9L)]
    [InlineData("2,0", '|', 4002L)]
    public void Part1_CalcValue(string pos, char type, long expected)
    {
        Assert.Equal(expected, Day09.CalcValue(pos: NewPoint(pos), type: type));
    }


    [Theory]
    [InlineData("2,2", '#', 2003L, 0L)]
    [InlineData("0,2", '|', 3L, 6L)]
    [InlineData("2,0", '-', 2001L, 6003L)]
    [InlineData("1,2", 'F', 1003L, 5015L)]
    [InlineData("2,2", '7', 2003L, 14021L)]
    [InlineData("0,0", 'L', 1L, 11L)]
    [InlineData("3,4", 'J', 3005L, 39065L)]
    [InlineData("1,2", '.', 1003L, 0L)]
    public void NewNode_CreatesNode(string pos, char type, long expectedFactor, long expectedValue)
    {
        var position = NewPoint(pos);

        var node = new Day09.Node(position, type);

        Assert.Same(position, node.Position);
        Assert.Equal(type, node.NodeType);
        Assert.Equal(expectedFactor, node.Factor);
        Assert.Equal(expectedValue, node.Value);
    }
    [Theory]
    [InlineData("1,1", 2004L)]
    [InlineData("0,0", 0L)]
    [InlineData("0,4", 55L)]
    [InlineData("9,5", 18012L)]
    public void Part1_LoadNodes(string pos, long expectedValue)
    {
        Assert.Equal(expectedValue, Day09.PopulateNodes(Example)[NewPoint(pos)].Value);
    }
    [Theory]
    [InlineData("0,0", "F")]
    [InlineData("9,0", "7")]
    [InlineData("0,9", "L")]
    [InlineData("9,9", "J")]
    [InlineData("9,4", "7")]
    [InlineData("3,2", "|")]
    public void Part1_ValidTypes(string pos, string expectedTypesString)
    {
        var nodes = Day09.PopulateNodes(Example);

        Day09.Point size = new Day09.Point(nodes.Values.Max(n => n.Position.X), nodes.Values.Max(n => n.Position.Y));
        var node = nodes[NewPoint(pos)];
        var validTypes = node.ValidTypes(nodes);
        var expectedTypes = expectedTypesString.ToCharArray().ToHashSet();
        Assert.Equal(expectedTypes, validTypes);
    }

    [Fact]
    public void GetSize() => Assert.Equal(new Day09.Point(9, 9), Day09.GetSize(Day09.PopulateNodes(Example)));
    [Fact]
    public void CalcBoardTime() => Assert.Equal(50104L, Day09.CalcBoardTime(Day09.PopulateNodes("F-7\r\n|#|\r\nL-J")));

    [Fact]
    public void Part1_Example() => Assert.Equal("1853455", Part1(Example));

    [Fact]
    public void Part2_Example() => Assert.Equal("2663193", Part2(Example));
}
