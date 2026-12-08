using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Days;

public class Day08 : IDay
{
    private static long CalcSteps(long minsize, long pwdLength)
    {
        long lenght = minsize - pwdLength;
        long steps = (long)Math.Ceiling((-1 + Math.Sqrt(1 + 8 * lenght)) / 2);
        return steps;
    }

    public (string seed, long index, long length) ParseInput(string input)
    {
        var lines = input.Lines();
        string seed = lines[0].Split(": ")[1];
        long index = long.Parse(lines[1].Split(": ")[1]);
        long length = long.Parse(lines[2].Split(": ")[1]);
        return (seed, index, length);
    }

    public string Part1(string input)
    {
        var (seed, index, length) = ParseInput(input);
        return CalcPassword(seed, index, length);
    }

    public string Part2(string input)
    {
        var (seed, index, length) = ParseInput(input);
        return CalcPassword(seed, index+ 100000000000000L, length);
    }
    public static string CalcPassword(string seed, long index, long length)
    {
        StringBuilder sb = new();
        for (long i = index; i < index + length; i++)
        {
            var c = CaclcAtIndex(seed, i);
            sb.Append(c);
        }
        return sb.ToString();
    }

    public static char CaclcAtIndex(string seed, long index)
    {
        long calcIndex = index - 1;
        long steps = 0L;
        while (calcIndex >= seed.Length)
        {
            steps = CalcSteps(calcIndex + 1, seed.Length);
            calcIndex = CalcPreviousIndex(seed.Length, steps, calcIndex);
        }
        return seed[Convert.ToInt32(calcIndex)];
    }

    private static long CalcPreviousIndex(int seedlength, long steps, long calcIndex)
    {
        var prevLength = (seedlength + (steps * (steps + 1)) / 2) - steps;
        var prevLastIndex = prevLength - 1;
        var p1 = calcIndex - prevLastIndex;
        var p2 = steps - p1;
        var p3 = (steps - 1) + p2;
        return p3;
    }

}
