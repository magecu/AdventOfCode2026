using System.Runtime.Intrinsics.Arm;

namespace AdventOfCode2026.Days;

public class Day06 : IDay
{
    public class Node
    {
        public int Id { get; set; }
        public HashSet<Node> Neighbours { get; set; } = new HashSet<Node>();
        public int Row=-1;
        public int Column=-1;
        public Node(int id)
        {
            Id = id;
        }

        public void SetPosition(int row, int column)
        {
            Row = row;
            Column = column;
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
        if(nodes.ContainsKey(neighbourId)) return;
        nodes[neighbourId] = new Node(neighbourId);
    }

    public static Dictionary<int,Node> BuildGrid(string example)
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

    public string Part1(string input) {
        var grid=BuildGrid(input);
        var square=CalcSqare(grid);
        var squaresize=SquareSize(grid);
        var pos = squaresize / 2;
        return square[pos,pos]?.Id.ToString() ?? String.Empty;
    }

    public static Node?[,] CalcSqare(Dictionary<int, Node> grid)
    {
        int squareSize = SquareSize(grid); 
        Node?[,] square = new Node?[squareSize, squareSize];
        Node corner = grid.Where(kvp => kvp.Value.Neighbours.Count == 2).OrderBy(kvp => kvp.Key).First().Value;
        square[0, 0] = corner;
        corner.SetPosition(0, 0);
        Node[] neighbours =corner.Neighbours.OrderBy(n => n.Neighbours.Count).ToArray();
        square[0, 1] = neighbours[0];
        square[1, 0] = neighbours[1];
        for (int row = 0; row < squareSize; row++)
        {
            CalcRow(grid, square, row, squareSize);
        }
        return square;
    }

    private static void CalcRow(Dictionary<int, Node> grid, Node?[,] square, int row, int squareSize)
    {
        for (int col=0; col<squareSize-1; col++)
        {
            Node? node = square[row, col];
            if(node== null) continue;
            RemoveFromNeighbours(grid, node);
            Node[] neighbours = node.Neighbours.OrderBy(n => n.Neighbours.Count).ToArray();
            if (square[row, col + 1] == null && neighbours.Length > 0)
            {
                square[row, col + 1] = neighbours[0];
            }
            if (row<squareSize-1 && square[row+1, col] == null && neighbours.Length>1)
            {
                square[row+1, col] = neighbours[1];
            }
        }
    }

    public static void RemoveFromNeighbours(Dictionary<int, Node> grid, Node node)
    {
        foreach (Node neighbour in node.Neighbours.ToList())
        {
            neighbour.Neighbours.Remove(node);
        }
    }


    public string Part2(string input) => throw new NotImplementedException();

}
