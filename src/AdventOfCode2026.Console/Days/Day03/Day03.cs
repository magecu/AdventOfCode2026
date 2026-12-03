namespace AdventOfCode2026.Days;

public class Day03 : IDay
{
    private readonly record struct GridPosition(int Row, int Column)
    {
        public bool IsTree(string[] lines) => lines[Row][Column] == Tree;
    }

    const char Tree = '#';
    public string Part1(string input) {
        string[] lines = input.Lines();
        long squares = 0;
        for (int row = 0; row < lines.Length-1; row++)
        {
            for (int column = 0; column < lines[row].Length-1; column++)
            {
                if (new GridPosition(row, column).IsTree(lines))
                {
                    squares+= GetSquares(lines, row, column);
                }
            }
        }
        return squares.ToString();
    }

    public static long GetSquares(string[] lines, int row, int column)
    {
        
        if (!new GridPosition(row, column).IsTree(lines))
        {
            return 0;
        }
        int squares = 0;
        int maxdist = lines.Length - Math.Max(row, column);
        for (int i = 1; i < maxdist; i++)
        {
            GridPosition topRightCorner = new(row, column + i);
            GridPosition bottomLeftCorner = new(row + i, column);
            GridPosition bottomRightCorner = new(row + i, column + i);

            if (   topRightCorner.IsTree(lines)
                && bottomLeftCorner.IsTree(lines)
                && bottomRightCorner.IsTree(lines))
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
                if (new GridPosition(row, column).IsTree(lines))
                {
                    squares += GetRotatedSquares(lines, row, column);
                }
            }
        }
        return squares.ToString();
    }

    public static long GetRotatedSquares(string[] lines, int row, int column)
    {
        if (!new GridPosition(row, column).IsTree(lines))
        {
            return 0;
        }

        int squares = 0;
        int rowsBelow = lines.Length - row - 1;
        int columnsRight = lines[0].Length - column - 1;
        int maxVerticalStep = Math.Min(column, rowsBelow - 1);

        for (int verticalStep = 0; verticalStep <= maxVerticalStep; verticalStep++)
        {
            int maxHorizontalStep = Math.Min(columnsRight, rowsBelow - verticalStep);
            for (int horizontalStep = 1; horizontalStep <= maxHorizontalStep; horizontalStep++)
            {
                GridPosition rightCorner = new(row + verticalStep, column + horizontalStep);
                GridPosition bottomCorner = new(row + verticalStep + horizontalStep, column + horizontalStep - verticalStep);
                GridPosition leftCorner = new(row + horizontalStep, column - verticalStep);

                if (rightCorner.IsTree(lines)
                    && bottomCorner.IsTree(lines)
                    && leftCorner.IsTree(lines))
                {
                    squares++;
                }
            }
        }

        return squares;
    }
}
