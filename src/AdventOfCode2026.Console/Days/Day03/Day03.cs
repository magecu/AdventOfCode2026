namespace AdventOfCode2026.Days;

public class Day03 : IDay
{
    const char Tree = '#';
    public string Part1(string input) {
        string[] lines = input.Lines();
        long squares = 0;
        for (int row = 0; row < lines.Length-1; row++)
        {
            for (int column = 0; column < lines[row].Length-1; column++)
            {
                if (lines[row][column] == Tree)
                {
                    squares+= GetSquares(lines, row, column);
                }
            }
        }
        return squares.ToString();
    }

    public static long GetSquares(string[] lines, int row, int column)
    {
        
        if (lines[row][column]!=Tree)
        {
            return 0;
        }
        int squares = 0;
        int maxdist = lines.Length - Math.Max(row, column);
        for (int i = 1; i < maxdist; i++)
        {
            if(lines[row][column+i] == Tree && lines[row+i][column] == Tree && lines[row+i][column+i] == Tree)
            {
                squares++;
            }
        }
        return squares;
    }


    public string Part2(string input) {
        string[] lines = input.Lines();
        long squares = 0;
        for (int row = 0; row < lines.Length - 1; row++)
        {
            for (int column = 0; column < lines[row].Length - 1; column++)
            {
                if (lines[row][column] == Tree)
                {
                    squares += GetRotatedSquares(lines, row, column);
                }
            }
        }
        return squares.ToString();
    }

    public static long GetRotatedSquares(string[] lines, int row, int column)
    {

        if (lines[row][column] != Tree)
        {
            return 0;
        }
        int squares = 0;
        int maxXmove = Math.Min(lines[0].Length - column - 1, lines.Length - row - 1);
        int ymove = 0;
        int xmove = 1;
        while (xmove <= maxXmove && ymove + xmove < lines.Length - row && ymove <= column)
        {
            if (   lines[row + ymove][column + xmove] == Tree
                && lines[row + ymove+xmove][column + xmove-ymove] == Tree
                && lines[row + xmove][column - ymove] == Tree)
            {
                squares++;
            }
            xmove++;
            if (xmove > maxXmove || ymove + xmove >= lines.Length - row)
            {
                xmove = 1;
                ymove++;
            }
        }
        
        return squares;
    }
}
