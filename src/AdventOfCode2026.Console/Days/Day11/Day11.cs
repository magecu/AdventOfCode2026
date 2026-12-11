using System.Diagnostics;
using System.Numerics;
using Microsoft.Z3;

namespace AdventOfCode2026.Days;

public class Day11 : IDay
{
    long startValue = 2026;

    [DebuggerDisplay("Min:{Min},Max:{Max}")]
    public class Region(long min, long max) : IEquatable<Region>
    {
        public long Min { get; private set; } = Math.Min(min, max);
        public long Max { get; private set; } = Math.Max(min, max);
        public bool Equals(Region? other) => other is not null && Min == other.Min && Max == other.Max;
        public override bool Equals(object? obj) => obj is Region other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Min, Max);
        public long Count => Max - Min + 1;
        public void Merge(Region other)
        {
            if (other.Min-1 > this.Max || other.Max+1 < this.Min)
            {
                return;
            }
            Min = Math.Min(Min, other.Min);
            Max = Math.Max(Max, other.Max);
        }
        public bool Contains(long value) => value >= Min && value <= Max;
    }

    private long EvaluateProgram(string program)
    {
        var acc = startValue;
        var instructions = program.Lines();
        foreach (var instruction in instructions)
        {
            acc = EvaluateExpression(acc, instruction);
        }
        return acc;
    }
    private long TryParseLong(string input)
    {
        if (long.TryParse(input, out long result))
        {
            return result;
        }
        throw new Exception($"Unable to parse '{input}' as a long.");
    }

    private long EvaluateExpression(long accomulator, string instruction, bool test = true)
    {
        if (test && !IsValidExpression(accomulator, instruction)) return accomulator;
        if (instruction.Contains(" + "))
        {
            var value = instruction.Split(" + ")[1].Split(" if ")[0];
            return accomulator + TryParseLong(value);
        }
        if (instruction.Contains(" - "))
        {
            var value = instruction.Split(" - ")[0].Split(" = ")[1];
            return TryParseLong(value) - accomulator;
        }
        return 0;
    }

    private bool IsValidExpression(long accumulator, string instruction)
    {
        if (instruction.Contains(" > "))
        {
            return accumulator > TryParseLong(instruction.Split(" > ")[1]);
        }
        if (instruction.Contains(" < "))
        {
            return accumulator < TryParseLong(instruction.Split(" < ")[1]);
        }
        return true;

    }

    private long BackwardProgram(string input, int maxSteps=0)
    {
        var lines = input.Lines().ToList();
        lines.Reverse();
        HashSet<Region> possibleRanges = new HashSet<Region>();
        possibleRanges.Add(new Region(startValue, startValue));
        if(maxSteps<=0)
        {
            maxSteps = lines.Count;
        }
        for (int i = 0; i < maxSteps; i++)
        {
            var instruction = lines[i];
            HashSet<Region> newPossibleValues = new HashSet<Region>();
            foreach (var value in possibleRanges)
            {
                HashSet<Region> newValues = EvaluateExpressionReverse(value, instruction);
                newPossibleValues.UnionWith(newValues);
            }
            possibleRanges = newPossibleValues;
            MergeRegions(possibleRanges);
        }
        return possibleRanges.Sum(r=>r.Count);
    }

    private void MergeRegions(HashSet<Region> possibleValues)
    {
        var mergedRegions = new HashSet<Region>();
        var orderedRegions = possibleValues.OrderBy(r => r.Min).ToList();
        HashSet<Region> discarded = new HashSet<Region>();
        var runner= orderedRegions[0]; ;
        for ( int i = 1; i < orderedRegions.Count; i++)
        {
            var nextRegion = orderedRegions[i];
            if (!(runner.Min - 1 > nextRegion.Max || runner.Max + 1 < nextRegion.Min))
            {
                runner.Merge(nextRegion);
                discarded.Add(nextRegion);
            }
            else
            {
                mergedRegions.Add(runner);
                runner = nextRegion;
            }
        }
        mergedRegions.Add(runner);
        possibleValues.Clear();
        possibleValues.UnionWith(mergedRegions);
    }
    private HashSet<Region> EvaluateExpressionReverse(Region region, string instruction)
    {
        HashSet<Region> resultSet = new HashSet<Region>();
        long v1 = SimpleEvaluateExpressionReverse(region.Min, instruction);
        long v2 = SimpleEvaluateExpressionReverse(region.Max, instruction);
        var nextRegion= new Region(v1, v2);
        if (!instruction.Contains(" > ") && !instruction.Contains(" < "))
        {
            return new HashSet<Region> { nextRegion };
        }
        long limit = TryParseLong(instruction.Split(' ').Last());
        if (instruction.Contains(" > "))
        {
            AddLimited(resultSet, region.Min, region.Max, limit, "<=");
            AddLimited(resultSet, nextRegion.Min, nextRegion.Max, limit, ">");
        }
        else
        {
            AddLimited(resultSet, region.Min, region.Max, limit, ">=");
            AddLimited(resultSet, nextRegion.Min, nextRegion.Max, limit, "<");
        }
        return resultSet;

    }

    private void AddLimited(HashSet<Region> resultSet, long min, long max, long limit, string comparisonType)
    {
        switch (comparisonType)
        {
            case ">":
                if (max > limit)
                {
                    resultSet.Add(new Region(Math.Max(min, limit+ 1), max));
                }
                break;
            case "<":
                if (min < limit)
                {
                    resultSet.Add(new Region(min, Math.Min(max, limit - 1)));
                }
                break;
            case ">=":
                if (max >= limit)
                {
                    resultSet.Add(new Region(Math.Max(min, limit), max));
                }
                break;
            case "<=":
                if (min <= limit)
                {
                    resultSet.Add(new Region(min, Math.Min(max, limit)));
                }
                break;
        }
    }
    private long SimpleEvaluateExpressionReverse(long value, string instruction)
    {
        if (instruction.Contains(" + "))
        {
            var addValue = instruction.Split(" + ")[1].Split(" if ")[0];
            return value - TryParseLong(addValue);
        }
        var subValue = instruction.Split(" - ")[0].Split(" = ")[1];
        return TryParseLong(subValue) - value;
    }


    public string Part1(string input) => EvaluateProgram(input).ToString();

    public string Part2(string input) => BackwardProgram(input).ToString();

}
