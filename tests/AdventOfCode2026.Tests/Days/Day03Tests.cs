using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day03Tests : DayTestBase<Day03>
{
    [Theory]
    [InlineData("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1")]
    [InlineData("#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "5")]
    public void Part1_Examples(string input, string expected) => Assert.Equal(expected, Part1(input));

    [Theory]
    [InlineData(0,0, "#####\r\n#####\r\n#####\r\n#####\r\n#####", "4")]
    [InlineData(0, 0, "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "2")]
    [InlineData(0, 1, "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "0")]
    [InlineData(0, 2, "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "1")]
    [InlineData(0, 4, "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "0")]
    [InlineData(2, 0, "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "1")]
    [InlineData(2, 2, "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", "1")]
    public void GetSquares_Part1(int row, int column,string input, string expected) => Assert.Equal(expected, Day03.GetSquares(input.Lines(), row, column).ToString());

    [Theory]
    [InlineData(0, 0, "#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "1")]
    [InlineData(0, 1, "#...#\r\n.....\r\n.....\r\n.....\r\n#...#", "0")]
    [InlineData(0, 1, ".#...\r\n....#\r\n.....\r\n#....\r\n...#.", "1")]
    [InlineData(0, 2, "..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", "1")]
    [InlineData(3, 1, "..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", "0")]
    [InlineData(0, 0, "#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", "2")]
    [InlineData(0, 3, "#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", "2")]
    public void GetRotatedSquares_Part1(int row, int column, string input, string expected) => Assert.Equal(expected, Day03.GetRotatedSquares(input.Lines(), row, column).ToString());



    [Theory]
    [InlineData("#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", "6")]
    [InlineData("#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", "196")]
    public void Part2_Examples(string input, string expected) => Assert.Equal(expected, Part2(input));
}
