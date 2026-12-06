using System.Diagnostics;
using System.Runtime.Intrinsics.Arm;

namespace AdventOfCode2026.Days;

public class Day06 : IDay
{
    [DebuggerDisplay("Id = {Id}, Row = {Row}, Column = {Column}")]
    public class Node
    {
        public int Id { get; set; }
        public HashSet<Node> Neighbours { get; set; } = new HashSet<Node>();
        public int Row { get; set; } = -1;
        public int Column { get; set; } = -1;
        public Node(int id)
        {
            Id = id;
        }
        public Node(int id, int row, int column)
        {
            Id = id;
            Row = row;
            Column = column;
        }

        public void SetPosition(Node?[,] square, int row, int column)
        {
            square[row, column] = this;
            Row = row;
            Column = column;
        }

        public override string ToString()
        {
            return $"{Row},{Column}";
        }
    }

    public static Dictionary<int, Node> AddNode(string input, Dictionary<int, Node> nodes)
    {
        string[] parts = input.Split('-');
        int nodeId = int.Parse(parts[0]);
        HashSet<int> neighbourIds = [.. parts[1].Split(',').Select(int.Parse)];
        SimpleAddNode(nodeId, nodes);
        foreach (int neighbourId in neighbourIds)
        {
            SimpleAddNode(neighbourId, nodes);
            nodes[neighbourId].Neighbours.Add(nodes[nodeId]);
            nodes[nodeId].Neighbours.Add(nodes[neighbourId]);
        }
        return nodes;
    }

    private static void SimpleAddNode(int neighbourId, Dictionary<int, Node> nodes)
    {
        if (nodes.ContainsKey(neighbourId)) return;
        nodes[neighbourId] = new Node(neighbourId);
    }

    public static Dictionary<int, Node> BuildGrid(string example)
    {
        Dictionary<int, Node> nodes = [];
        string[] lines = example.Lines();
        foreach (string line in lines)
        {
            AddNode(line, nodes);
        }
        return nodes;
    }

    public static int SquareSize(Dictionary<int, Node> grid)
    {
        return Convert.ToInt32(Math.Sqrt(grid.Keys.Count));
    }


    public static Node?[,] CalcSqare(Dictionary<int, Node> grid)
    {
        int squareSize = SquareSize(grid);
        Node?[,] square = new Node?[squareSize, squareSize];
        Node corner = grid.Where(kvp => kvp.Value.Neighbours.Count == 2).OrderBy(kvp => kvp.Key).First().Value;
        HashSet<Node> visited = new HashSet<Node>();
        visited.Add(corner);
        corner.SetPosition(square, 0, 0);
        var neighbours = corner.Neighbours.OrderBy(n => n.Id).ToList();
        neighbours[0].SetPosition(square, 0, 1);
        neighbours[1].SetPosition(square, 1, 0);
        visited.Add(neighbours[0]);
        visited.Add(neighbours[1]);
        BuildNeighbours(grid, visited, square, neighbours[0], squareSize);
        BuildNeighbours(grid, visited, square, neighbours[1], squareSize);
        return square;
    }

    private static void BuildNeighbours(Dictionary<int, Node> grid, HashSet<Node> visited, Node?[,] square, Node node, int squareSize)
    {
            var toBuild = node.Neighbours.Except(visited).ToList();
            if (toBuild.Count == 0) return;
            foreach (Node neighbour in toBuild)
            {
                int row = node.Row;
                int column = node.Column;
                if (row > 0 && square[row - 1, column] == null && CheckNeighbours(row - 1, column, neighbour, node, squareSize))
                {
                    neighbour.SetPosition(square, row - 1, column);
                }
                else if (row < squareSize - 1 && square[row + 1, column] == null && CheckNeighbours(row + 1, column, neighbour, node, squareSize))
                {
                    neighbour.SetPosition(square, row + 1, column);
                }
                else if (column > 0 && square[row, column - 1] == null && CheckNeighbours(row, column - 1, neighbour, node, squareSize))
                {
                    neighbour.SetPosition(square, row, column - 1);
                }
                else if (column < squareSize - 1 && square[row, column + 1] == null && CheckNeighbours(row, column + 1, neighbour, node, squareSize))
                {
                    neighbour.SetPosition(square, row, column + 1);
                }
                else
                {
                    continue;
                }
                visited.Add(neighbour);
            }
            if (toBuild.Count(n => !visited.Contains(n)) == 1)
            {
                var lastNode = toBuild.First(n => !visited.Contains(n));
                SetNodeToLastAvailableSpot(square, visited, node, lastNode);
            }
            foreach (Node neighbour in toBuild.Where(n => n.Row >= 0).ToList())
            {
                BuildNeighbours(grid, visited, square, neighbour, squareSize);
            }

    }

    private static void SetNodeToLastAvailableSpot(Node?[,] square, HashSet<Node> visited, Node node, Node lastNode)
    {
        var freeSpots = new List<(int Row, int Column)>();
        foreach (var (rowOffset, columnOffset) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
        {
            int row = node.Row + rowOffset;
            int column = node.Column + columnOffset;
            if (row >= 0 && row < square.GetLength(0)
                && column >= 0 && column < square.GetLength(1)
                && square[row, column] == null)
            {
                freeSpots.Add((row, column));
            }
        }
        if (freeSpots.Count == 1)
        {
            var (row, column) = freeSpots[0];
            lastNode.SetPosition(square, row, column);
            visited.Add(lastNode);
        }
    }

    private static bool CheckNeighbours(int row, int column, Node node, Node parent, int squareSize)
    {
        if (node.Neighbours.Count == 2 && (row == 0 || row == squareSize - 1) && (column == 0 || column == squareSize - 1))
            return true;

        return node.Neighbours.Any(neighbour => neighbour != parent
            && neighbour.Row >= 0 && neighbour.Column >= 0
            && Math.Abs(neighbour.Row - row) + Math.Abs(neighbour.Column - column) == 1);
    }

    public static void RemoveFromNeighbours(Dictionary<int, Node> grid, Node node)
    {
        foreach (Node neighbour in grid.Values.Where(n => n.Neighbours.Contains(node)).ToList())
        {
            neighbour.Neighbours.Remove(node);
        }
    }

    public string Part1(string input)
    {
        var grid = BuildGrid(input);
        var square = CalcSqare(grid);
        var squaresize = SquareSize(grid);
        var pos = squaresize / 2;
        return square[pos, pos]!.Id.ToString();
    }

    public List<Node> FixedNodes = [new(1, 47, 30), new(2, 29, 59), new(3, 56, 35)];
    public int NodeId = 2026;

    public string Part2(string input)
    {
        var grid = BuildGrid(input);
        var square = CalcSqare(grid);
        var squaresize = SquareSize(grid);
        RotateFlipSquareToMatch(grid, FixedNodes);
        return grid[NodeId]!.ToString();
    }

    public static (int row, int column) GetPosition(Dictionary<int, Node> grid, int nodeid)
    {
        var node = grid[nodeid];
        return (node.Row, node.Column);
    }

    /// <summary>Matches the fixed positions by rotating, mirroring and translating all node coordinates in place.</summary>
    public static void RotateFlipSquareToMatch(Dictionary<int, Node> grid, List<Node> fixedNodes)
    {
        int sourceRow = grid[fixedNodes[0].Id].Row;
        int sourceColumn = grid[fixedNodes[0].Id].Column;
        int targetRow = fixedNodes[0].Row;
        int targetColumn = fixedNodes[0].Column;
        List<(int SourceRow, int SourceColumn, int TargetRow, int TargetColumn)> relativePositions = fixedNodes.Select(target => (
            SourceRow: grid[target.Id].Row - sourceRow,
            SourceColumn: grid[target.Id].Column - sourceColumn,
            TargetRow: target.Row - targetRow,
            TargetColumn: target.Column - targetColumn)).ToList();

        foreach (bool mirror in new[] { false, true })
        {
            for (int rotations = 0; rotations < 4; rotations++)
            {
                if (!relativePositions.All(position =>
                    Orient(position.SourceRow, position.SourceColumn, rotations, mirror)
                    == (position.TargetRow, position.TargetColumn)))
                {
                    continue;
                }

                foreach (Node node in grid.Values)
                {
                    var (row, column) = Orient(node.Row - sourceRow, node.Column - sourceColumn, rotations, mirror);
                    node.Row = row + targetRow;
                    node.Column = column + targetColumn;
                }
                return;
            }
        }
    }

    private static (int Row, int Column) Orient(int row, int column, int rotations, bool mirror)
    {
        if (mirror) column = -column;
        for (int rotation = 0; rotation < rotations; rotation++)
        {
            (row, column) = (column, -row);
        }
        return (row, column);
    }
}
