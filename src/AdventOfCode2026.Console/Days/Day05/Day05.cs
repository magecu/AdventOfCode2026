using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace AdventOfCode2026.Days;

public class Day05 : IDay
{
    public static string CalculateFormula(string input, string formula)
    {
        string output = input;
        if (string.IsNullOrEmpty(formula)) return output;
        foreach (var item in formula.Replace("[", null).Split("]", StringSplitOptions.RemoveEmptyEntries))
        {
            output = Calculate(output, item);
        }
        return output;
    }

    private static string Calculate(string input, string operation)
    {
        string output = input;
        if (string.IsNullOrEmpty(operation)) return output;
        else if (operation.StartsWith("*")) output = Multiply(input, operation);
        else if (operation.StartsWith("/")) output = Divide(input, operation);
        else if (operation.Contains("->")) output = output.Replace(operation.Split("->")[0], operation.Split("->")[1]);
        else if (operation.Contains("oct")) output = Convert.ToString(long.Parse(output), 8);
        else if (operation.Contains("bksp")) output = BackSpace(output);
        else output = Append(output, operation);
        return output.Length > 4 ? input : output;
    }

    private static string BackSpace(string output)
    {
        return output.Length > 1 ? output.Remove(output.Length - 1) : "0";
    }

    private static string Multiply(string input, string operation)
    {
        var multiplier = long.Parse(operation.Remove(0, 1));
        var value = long.Parse(input);
        var result = value * multiplier;
        return result.ToString();
    }
    private static string Divide(string input, string operation)
    {
        var multiplier = long.Parse(operation.Remove(0, 1));
        var value = long.Parse(input);
        var result = value / multiplier;
        return result.ToString();
    }

    private static string Append(string input, string action)
    {
        if (input == "0") input = "";
        return input + action;
    }

    public string Part1(string input)
    {
        string output = "0";
        HashSet<string> formulas = PreparePermutations(input.Split(" ").ToList());
        var results = formulas.Select(formula => CalculateFormula(output, formula)).ToHashSet();
        return results.Select(p => long.Parse(p)).Sum().ToString();
    }

    private HashSet<string> PreparePermutations(List<string> operators)
    {
        HashSet<string> formulas = new HashSet<string>();
        for (int length = 1; length < 4; length++)
        {
            formulas = formulas.Union(CreatePermutations(operators, length)).ToHashSet();
        }
        return formulas;
    }

    private IEnumerable<string> CreatePermutations(List<string> operators, int length)
    {
        HashSet<string> formulas = new HashSet<string>();
        foreach (var op in operators)
        {
            if (length == 1)
            {
                formulas.Add($"[{op}]");
            }
            else
            {
                foreach (var formula in CreatePermutations(operators, length - 1))
                {
                    formulas.Add($"[{op}]{formula}");
                }
            }
        }
        return formulas;
    }

    public string Part2(string input)
    {
        HashSet<string> results = BuildResults(input.Split(" ").ToList());
        return results.Select(p => long.Parse(p)).Sum().ToString();
    }

    private HashSet<string> BuildResults(List<string> operators)
    {
        HashSet<string> combinations = ["0"];
        HashSet<string> exhaustedCombinations = [];
        while (combinations.Count > 0)
        {
            string combination = combinations.First();
            combinations.Remove(combination);
            foreach (string op in operators)
            {
                string newCombination = CalculateFormula(combination, op);
                if (!exhaustedCombinations.Contains(newCombination))
                {
                    combinations.Add(newCombination);
                }
            }
            exhaustedCombinations.Add(combination);
        }
        return exhaustedCombinations;
    }
}
