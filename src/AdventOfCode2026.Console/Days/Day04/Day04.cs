using System.Drawing;
using Microsoft.Extensions.Logging;

namespace AdventOfCode2026.Days;

public class Day04 : IDay
{
    private const string ValidColors = "roygbv";

    public static int MinBarcode(string input)
    {
        var colors = input.ToCharArray().ToHashSet();
        colors.Remove('?');
        if (colors.Count <= 1)
            return 1;
        int result = SearchMinBlock(input, colors, colors.Count);
        return result;
    }

    private static int SearchMinBlock(string input, HashSet<char> colors, int count)
    {
        if (count == input.Length)
            return count;

        char?[] pattern = new char?[count];
        for (int offset = 0; offset < input.Length; offset += count)
        {
            if (!FillPattern(pattern, input, offset))
            {
                return SearchMinBlock(input, colors, count + 1);
            }
        }
        return count;
    }

    private static bool FillPattern(char?[] pattern, string input, int offset)
    {
        for (int i = 0; i < pattern.Length && i + offset < input.Length; i++)
        {
            char color = input[offset + i];
            if (color == '?')
            {
                continue;
            }
            if (pattern[i] is char expectedColor && color != expectedColor)
            {
                return false; ;
            }
            else
            {
                pattern[i] = input[offset + i];
            }         
        }
        return true;
    }

    public string Part1(string input){
        var lines = input.Lines().ToList();
        int cost = 0;
        lines.ForEach(line => cost += MinBarcode(line));
        return cost.ToString();
    }

    public string Part2(string input) {
        var lines = input.Lines();
        string intString=string.Join(null, lines);
        int cost = MinBarcode(intString);
        return cost.ToString();

    }
}
