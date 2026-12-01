using System.Numerics;

namespace AdventOfCode2026.Days;

public class Day01 : IDay
{
    public string Part1(string input) => MultTop3(input);

    private static string MultTop3(string input)
    {
        string grouped=input.Lines().Select(line=>long.Parse(line)).GroupBy(num=>num).ToDictionary(g=>g.Key, g=>g.Count()).OrderByDescending(d=>d.Value).Take(3).Select(d=>d.Key).Aggregate(1L,(a,b)=>a*b).ToString();
        return grouped;        
    }

    public string Part2(string input) => MultLast3(input);

    private static string MultLast3(string input)
    {
        string grouped = input.Lines().Select(line => long.Parse(line)).GroupBy(num => num).ToDictionary(g => g.Key, g => g.Count()).OrderBy(d => d.Value).Take(3).Select(d => d.Key).Aggregate(1L, (a, b) => a * b).ToString();
        return grouped;
    }
}
