using System.Text;

namespace AdventOfCode2026.Days;

public class Day02 : IDay
{
    private const string pattern = "roygbv";
    private const string maxPattern = "rvbgyo";

    public static HashSet<char> Colors()
    {
        return pattern.ToCharArray().ToHashSet();
    }

    public static int Distance(string input)
    {
        var extendedPattern = pattern + pattern;
        var idx1 = extendedPattern.IndexOf(input[0]);
        extendedPattern = extendedPattern.Substring(idx1 + 1);
        var idx2 = extendedPattern.IndexOf(input[1]);
        return idx2 + 1;
    }

    public static Dictionary<string, int> CalculateDistances()
    {
        var colors = Colors().ToList();
        Dictionary<string, int> distances = new Dictionary<string, int>();
        foreach (var c1 in colors)
        {
            foreach (var c2 in colors)
            {
                var distance = Distance($"{c1}{c2}");
                distances[$"{c1}{c2}"] = distance;
            }
        }
        return distances;
    }



    public string Part1(string input)
    {
        var distances = CalculateDistances();
        long totalDistance = 0;
        var extendedInput = 'r' + input;
        for (int i = 0; i < extendedInput.Length - 1; i++)
        {
            var pair = $"{extendedInput[i]}{extendedInput[i + 1]}";
            totalDistance += distances[pair];
        }
        return totalDistance.ToString();
    }


    public static string MaxDistancePattern(char input)
    {
        string extended = maxPattern + maxPattern;
        return extended.Substring(extended.IndexOf(input), maxPattern.Length);
    }

    public static Dictionary<char, int> LetterCount(string input)
    {
        Dictionary<char, int> counts = new Dictionary<char, int>();
        foreach (var c in pattern)
        {
            var count = input.Count(x => x == c);
            if (count > 0)
            {
                counts.Add(c, count);
            }
        }
        return counts;
    }
    public string Part2(string input)
    {
        var counts = LetterCount(input);
        int count = 0;
        char currentColor = 'r';
        long totalDistance = 0;
        StringBuilder sb = new StringBuilder();
        while (counts.Count > 0)
        {
            if (counts.ContainsKey(currentColor))
            {
                count = counts[currentColor];
                counts.Remove(currentColor);
            }
            else
            {
                count = 0;
            }
            totalDistance+= count * 6;

            (char? nextcolor, int distance)=GetNextColor(counts,currentColor);
            if(nextcolor == null)
            {
                break;
            }
            currentColor = nextcolor.Value;
            sb.Append(currentColor);
            totalDistance += distance;
        }
        return totalDistance.ToString();
    }

    private (char? currentCollor, int distance) GetNextColor(Dictionary<char, int> counts, char currentColor)
    {
        string maxPattern = MaxDistancePattern(currentColor);
        for(int i = 1; i < maxPattern.Length; i++)
        {
            var nextColor = maxPattern[i];
            if (counts.ContainsKey(nextColor))
            {
                counts[nextColor]--;
                return (nextColor, Distance($"{currentColor}{nextColor}"));
            }
        }
        counts.Clear();
        return (null, 0);
    }
}
