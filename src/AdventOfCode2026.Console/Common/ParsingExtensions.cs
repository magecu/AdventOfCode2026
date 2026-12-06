namespace AdventOfCode2026;

public static class ParsingExtensions
{
    public static string[] Lines(this string input) =>
        input.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n', StringSplitOptions.None);

    public static string[][] Blocks(this string input) =>
        input.ReplaceLineEndings("\n").Trim('\n')
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(block => block.Split('\n'))
            .ToArray();

    public static int[] Ints(this string input) => input.Numbers(int.Parse);

    public static int[] ints(this string input) => input.Numbers(int.Parse);

    private static T[] Numbers<T>(this string input, Func<string, T> parse) =>
        System.Text.RegularExpressions.Regex.Matches(input, @"-?\d+").Select(m => parse(m.Value)).ToArray();
}
