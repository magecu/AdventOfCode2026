using Point = AdventOfCode2026.Days.Day09.Point;

namespace AdventOfCode2026.Tests;

public class Day09PointTests
{
    [Theory]
    [InlineData(3, 5)]
    [InlineData(0, 0)]
    [InlineData(-3, -5)]
    [InlineData(int.MinValue, int.MaxValue)]
    public void Equals_SameCoordinates_HaveEqualHashes(int x, int y)
    {
        var point = new Point(x, y);
        var other = new Point(x, y);

        Assert.True(point.Equals(other));
        Assert.True(other.Equals(point));
        Assert.True(point.Equals((object)other));
        Assert.Equal(point.GetHashCode(), other.GetHashCode());
    }

    [Theory]
    [InlineData(4, 5)]
    [InlineData(3, 6)]
    [InlineData(5, 3)]
    public void Equals_DifferentCoordinates_ReturnsFalse(int x, int y)
    {
        var point = new Point(3, 5);
        var other = new Point(x, y);

        Assert.False(point.Equals(other));
        Assert.False(point.Equals((object)other));
    }

    [Fact]
    public void Equals_NullOrDifferentType_ReturnsFalse()
    {
        var point = new Point(3, 5);

        Assert.False(point.Equals((Point?)null));
        Assert.False(point.Equals((object?)null));
        Assert.False(point.Equals((object)(3, 5)));
        Assert.True(point.Equals(point));
    }

    [Fact]
    public void Dictionary_EquivalentPoint_RetrievesValue()
    {
        var values = new Dictionary<Point, string> { [new Point(3, 5)] = "value" };

        Assert.Equal("value", values[new Point(3, 5)]);
        Assert.False(values.ContainsKey(new Point(5, 3)));
    }

    [Fact]
    public void HashSet_EquivalentPoint_IsFoundAndNotAddedTwice()
    {
        var points = new HashSet<Point> { new Point(3, 5) };

        Assert.Contains(new Point(3, 5), points);
        Assert.False(points.Add(new Point(3, 5)));
        Assert.True(points.Add(new Point(5, 3)));
        Assert.Equal(2, points.Count);
        Assert.True(points.Remove(new Point(3, 5)));
        Assert.DoesNotContain(new Point(3, 5), points);
    }
}
