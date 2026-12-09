using System.Collections.Immutable;
using System.Diagnostics;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode2026.Days;

public class Day09 : IDay
{
    public enum Directions
    {
        Up,
        Down,
        Left,
        Right,
    }
    private static readonly ImmutableDictionary<char, HashSet<Directions>> TypeBlocks = new Dictionary<char, HashSet<Directions>> {
        { '.', new HashSet<Directions>() },
        { '#', new HashSet<Directions> { Directions.Down, Directions.Up, Directions.Left, Directions.Right } },
        { '|', new HashSet<Directions> { Directions.Left, Directions.Right } },
        { '-', new HashSet<Directions> { Directions.Up, Directions.Down } },
        { 'F', new HashSet<Directions> { Directions.Left, Directions.Up } },
        { '7', new HashSet<Directions> { Directions.Up, Directions.Right } },
        { 'L', new HashSet<Directions> { Directions.Down, Directions.Left } },
        { 'J', new HashSet<Directions> { Directions.Down, Directions.Right } },
    }.ToImmutableDictionary();
    private static readonly ImmutableDictionary<char, HashSet<Directions>> TypeForceConnects = new Dictionary<char, HashSet<Directions>> {
        { '.', new HashSet<Directions> { } },
        { '#', new HashSet<Directions> { } },
        { '|', new HashSet<Directions> { Directions.Up, Directions.Down } },
        { '-', new HashSet<Directions> { Directions.Left, Directions.Right } },
        { 'F', new HashSet<Directions> { Directions.Down, Directions.Right } },
        { '7', new HashSet<Directions> { Directions.Down, Directions.Left } },
        { 'L', new HashSet<Directions> { Directions.Up, Directions.Right } },
        { 'J', new HashSet<Directions> { Directions.Up, Directions.Left } },
    }.ToImmutableDictionary();
    private static readonly ImmutableDictionary<char, long> TypeValues = new Dictionary<char, long> { { '.', 0 }, { '#', 0 }, { '|', 2 }, { '-', 3L }, { 'F', 5L }, { '7', 7L }, { 'L', 11L }, { 'J', 13L }, }.ToImmutableDictionary();

    [DebuggerDisplay("X:{X},Y:{Y}")]
    public class Point(int X, int Y) : IEquatable<Point>
    {
        public int X { get; } = X;
        public int Y { get; } = Y;
        public bool Equals(Point? other) => other is not null && X == other.X && Y == other.Y;
        public override bool Equals(object? obj) => obj is Point other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y);
    }

    [DebuggerDisplay("Pos:{Position} [Type:{NodeType}], Factor:{Factor}, Value:{Value}")]
    public class Node
    {
        public Point Position { get; }
        public char NodeType { get; set; }
        public long Factor { get; }
        public long Value => CalcValue(Position, NodeType);
        public Node(Point position, char type)
        {
            Position = position;
            NodeType = type;
            Factor = CalcFactor(Position);
        }

        public HashSet<char> ValidTypes(Dictionary<Point, Node> nodes)
        {
            if (NodeType != '.')
                return [NodeType];
            char leftType = nodes.ContainsKey(new Point(Position.X - 1, Position.Y)) ? nodes[new Point(Position.X - 1, Position.Y)].NodeType : '#';
            char rightType = nodes.ContainsKey(new Point(Position.X + 1, Position.Y)) ? nodes[new Point(Position.X + 1, Position.Y)].NodeType : '#';
            char upType = nodes.ContainsKey(new Point(Position.X, Position.Y - 1)) ? nodes[new Point(Position.X, Position.Y - 1)].NodeType : '#';
            char downType = nodes.ContainsKey(new Point(Position.X, Position.Y + 1)) ? nodes[new Point(Position.X, Position.Y + 1)].NodeType : '#';
            HashSet<char> validTypes = [];

            if (!TypeBlocks[upType].Contains(Directions.Down) && !TypeBlocks[downType].Contains(Directions.Up) && !TypeForceConnects[leftType].Contains(Directions.Right) && !TypeForceConnects[rightType].Contains(Directions.Left))
            {
                validTypes.Add('|');
            }
            if (!TypeBlocks[leftType].Contains(Directions.Right) && !TypeBlocks[rightType].Contains(Directions.Left) && !TypeForceConnects[upType].Contains(Directions.Down) && !TypeForceConnects[downType].Contains(Directions.Up))
            {
                validTypes.Add('-');
            }
            if (!TypeBlocks[downType].Contains(Directions.Up) && !TypeBlocks[leftType].Contains(Directions.Right) && !TypeForceConnects[upType].Contains(Directions.Down) && !TypeForceConnects[rightType].Contains(Directions.Left))
            {
                validTypes.Add('7');
            }
            if (!TypeBlocks[downType].Contains(Directions.Up) && !TypeBlocks[rightType].Contains(Directions.Left) && !TypeForceConnects[upType].Contains(Directions.Down) && !TypeForceConnects[leftType].Contains(Directions.Right))
            {
                validTypes.Add('F');
            }
            if (!TypeBlocks[upType].Contains(Directions.Down) && !TypeBlocks[leftType].Contains(Directions.Right) && !TypeForceConnects[downType].Contains(Directions.Up) && !TypeForceConnects[rightType].Contains(Directions.Left))
            {
                validTypes.Add('J');
            }
            if (!TypeBlocks[upType].Contains(Directions.Down) && !TypeBlocks[rightType].Contains(Directions.Left) && !TypeForceConnects[downType].Contains(Directions.Up) && !TypeForceConnects[leftType].Contains(Directions.Right))
            {
                validTypes.Add('L');
            }
            return validTypes;
        }

        public long CalcColor(Dictionary<Point, Node> nodes, Dictionary<int, HashSet<Node>> nodesByColor, Dictionary<Node, int> ColorByNode)
        {
            HashSet<Directions> directions = TypeForceConnects[NodeType];
            List<int> neighbourColors = [];
            if (directions.Contains(Directions.Up))
            {
                neighbourColors.Add(ColorByNode[nodes[new Point(Position.X, Position.Y - 1)]]);
            }
            if (directions.Contains(Directions.Down))
            {
                neighbourColors.Add(ColorByNode[nodes[new Point(Position.X, Position.Y + 1)]]);
            }
            if (directions.Contains(Directions.Left))
            {
                neighbourColors.Add(ColorByNode[nodes[new Point(Position.X - 1, Position.Y)]]);
            }
            if (directions.Contains(Directions.Right))
            {
                neighbourColors.Add(ColorByNode[nodes[new Point(Position.X + 1, Position.Y)]]);
            }

            if (neighbourColors.All(c => c <= 0))
            {
                ColorByNode[this] = nodesByColor.Keys.Max() + 1;
                nodesByColor[ColorByNode[this]] = new HashSet<Node> { this };
                nodesByColor[0].Remove(this);
            }
            else if (neighbourColors[0] == neighbourColors[1] && nodesByColor[0].Count > 1)
            {
                return -1;
            }
            else if (neighbourColors[0] == neighbourColors[1] && nodesByColor[0].Count == 1)
            {
                ColorByNode[this] = neighbourColors[0];
                nodesByColor[ColorByNode[this]].Add(this);
                nodesByColor[0].Remove(this);
            }
            else
            {
                ColorByNode[this] = neighbourColors.Where(c => c > 0).Min();
                nodesByColor[ColorByNode[this]].Add(this);
                var maxColor = neighbourColors.Where(c => c > 0).Max();
                if (maxColor != ColorByNode[this])
                {
                    ColorByNode.Where(kvp => kvp.Value == maxColor).ToList().ForEach(kvp => ColorByNode[kvp.Key] = ColorByNode[this]);
                    nodesByColor.Remove(maxColor);
                }
                nodesByColor[0].Remove(this);
            }
            return ColorByNode[this];
        }
    }

    public static long CalcFactor(Point pos)
    {
        return (1 + pos.Y + pos.X * 1000);
    }

    public static long CalcValue(Point pos, char type)
    {
        return TypeValues[type] * CalcFactor(pos);
    }


    public static Dictionary<Point, Node> PopulateNodes(string example)
    {
        Dictionary<Point, Node> nodes = new Dictionary<Point, Node>();
        var lines = example.Lines();
        for (var y = 0; y < lines.Length; y++)
        {
            var line = lines[y];
            for (var x = 0; x < line.Length; x++)
            {
                var c = line[x];
                var pos = new Point(x, y);
                var node = new Node(pos, '.');
                nodes[node.Position] = node;
                node.NodeType = c;
            }
        }
        return nodes;
    }

    public static long CalcBoardTime(Dictionary<Point, Node> board)
    {
        return board.Values.Sum(n => n.Value);
    }

    public static Dictionary<Point, Node> FillTrivialNodes(Dictionary<Point, Node> nodes)
    {
        bool setNode = true;
        Point size = GetSize(nodes);
        HashSet<Node> NotSetNodes = new HashSet<Node>(nodes.Values.Where(n => n.NodeType == '.'));
        while (setNode && NotSetNodes.Count > 0)
        {
            setNode = false;
            foreach (var node in NotSetNodes.ToList())
            {
                var validTypes = node.ValidTypes(nodes);
                if (validTypes.Count == 1)
                {
                    node.NodeType = validTypes.First();
                    setNode = true;
                    NotSetNodes.Remove(node);
                }
            }
        }
        return nodes;
    }

    public static Point GetSize(Dictionary<Point, Node> nodes)
    {
        return new Point(nodes.Values.Max(n => n.Position.X), nodes.Values.Max(n => n.Position.Y));
    }

    public string Part1(string input) => CalcBoardTime(FillTrivialNodes(PopulateNodes(input))).ToString();

    public string Part2(string input)
    {
        text = input;
        int stackSize = 800 * 1024 * 1024;
        Thread bigStackThread = new Thread(RunDeepRecursion, stackSize);
        bigStackThread.Start();
        bigStackThread.Join();
        return text;
    }


    string text;

    private void RunDeepRecursion()
    {
        text = CalcBoardTime(FillMissing(FillTrivialNodes(PopulateNodes(text)))).ToString();
    }

    private Dictionary<Point, Node> FillMissing(Dictionary<Point, Node> nodes)
    {
        Point size = GetSize(nodes);
        (var nodesByColor, var colorsByNode) = ColorNodes(nodes, size);

        //WriteBoardToConsole(nodes, size);
        //WriteColorsBoardToConsole(colorsByNode, size);

        Dictionary<int, Dictionary<Point, Node>> voids = GroupVoids(nodes);
        Dictionary<int, List<Dictionary<Point, Node>>> validcons = [];
        foreach (var v in voids)
        {
            validcons[v.Key] = CalculateValidConfigurations(v.Value, v.Value.Count(n => n.Value.NodeType == '.'), 0);
        }

        (nodesByColor, colorsByNode) = FillMissingVoids(nodes, nodesByColor, colorsByNode, validcons, voids,0);
        //WriteBoardToConsole(nodes, size);
        //WriteColorsBoardToConsole(colorsByNode, size);
        return nodes;

    }

    private (Dictionary<int, HashSet<Node>>? nodesByColor, Dictionary<Node, int>? colorsByNode) FillMissingVoids(Dictionary<Point, Node> nodes, Dictionary<int, HashSet<Node>> nodesByColor, Dictionary<Node, int> colorsByNode, Dictionary<int, List<Dictionary<Point, Node>>> validcons, Dictionary<int, Dictionary<Point, Node>> voids, int voidId)
    {

        foreach (var conf in validcons[voidId])
        {
            bool invalidColor = false;
            Dictionary<int, HashSet<Node>> nextNBC = nodesByColor.ToDictionary(kvp => kvp.Key, kvp => new HashSet<Node>(kvp.Value));
            Dictionary<Node, int> nextCBN = new Dictionary<Node, int>(colorsByNode);
            foreach (var node in conf.Values)
            {
                nodes[node.Position].NodeType = node.NodeType;
            }
            foreach (var position in voids[voidId].Values.Where(n=>n.NodeType=='.').Select(n=>n.Position))
            {
                var color = nodes[position].CalcColor(nodes, nextNBC, nextCBN);
                if (nextNBC[0].Count==0)
                {
                    return (nextNBC, nextCBN);
                }
                if (color == -1)
                {
                    invalidColor = true;
                    break;
                }
            }
            if (invalidColor) continue;
            (var retNBC, var retCBN) = FillMissingVoids(nodes, nextNBC, nextCBN, validcons, voids,voidId + 1);
            if (retCBN == null) continue;
            return (retNBC, retCBN) ;
        }
        return (null, null);
    }

    private List<Dictionary<Point, Node>> CalculateValidConfigurations(Dictionary<Point, Node> nodes, int dotCount, int paintedNodes)
    {
        List<Dictionary<Point, Node>> validcons = [];
        var node = nodes.Values.FirstOrDefault(n => { int vtcount = n.ValidTypes(nodes).Count; return n.NodeType == '.' && vtcount > 0 && vtcount < 4; });
        if (node == null && paintedNodes == dotCount)
        {
            return [nodes];
        }
        if (node == null)
        {
            return [];
        }
        foreach (var nodeType in node.ValidTypes(nodes))
        {
            var newNodes = DuplicateNodesDict(nodes);
            newNodes[node.Position].NodeType = nodeType;
            var vc = CalculateValidConfigurations(newNodes, dotCount, paintedNodes + 1);
            if (vc != null) validcons.AddRange(vc);
        }
        return validcons;
    }

    private Dictionary<Point, Node> DuplicateNodesDict(Dictionary<Point, Node> nodes)
    {
        return nodes.ToDictionary(kvp => kvp.Key, kvp => new Node(kvp.Value.Position, kvp.Value.NodeType));
    }

    private Dictionary<int, Dictionary<Point, Node>> GroupVoids(Dictionary<Point, Node> nodes)
    {
        Dictionary<int, Dictionary<Point, Node>> voids = [];
        var dots = nodes.Values.Where(n => n.NodeType == '.').ToHashSet();
        while (dots.Count > 0)
        {
            var node = dots.First();
            voids[voids.Count] = [];
            BuildVoid(node, nodes, dots, voids[voids.Count - 1]);
        }
        return voids;
    }

    private void BuildVoid(Node node, Dictionary<Point, Node> nodes, HashSet<Node> dots, Dictionary<Point, Node> voidNodes)
    {
        if (voidNodes.ContainsKey(node.Position)) return;
        voidNodes[node.Position] = new Node(node.Position, node.NodeType);
        if (node.NodeType != '.') return;
        dots.Remove(node);
        foreach (var direction in Enum.GetValues<Directions>())
        {
            Point next = direction switch
            {
                Directions.Up => new Point(node.Position.X, node.Position.Y - 1),
                Directions.Down => new Point(node.Position.X, node.Position.Y + 1),
                Directions.Left => new Point(node.Position.X - 1, node.Position.Y),
                Directions.Right => new Point(node.Position.X + 1, node.Position.Y),
                _ => throw new NotImplementedException(),
            };
            if (nodes.ContainsKey(next) && !voidNodes.ContainsKey(next))
            {
                BuildVoid(nodes[next], nodes, dots, voidNodes);
            }
        }
    }

    private Dictionary<Point, Node> FillMissingOld(Dictionary<Point, Node> nodes)
    {
        Point size = GetSize(nodes);
        (var nodesByColor, var colorsByNode) = ColorNodes(nodes, size);

        WriteBoardToConsole(nodes, size);
        WriteColorsBoardToConsole(colorsByNode, size);

        (nodesByColor, colorsByNode) = FillMissing(nodes, nodesByColor, colorsByNode, new Point(1, 0), new Point(0, 0), true);
        WriteBoardToConsole(nodes, size);
        WriteColorsBoardToConsole(colorsByNode, size);
        return nodes;

    }
    private (Dictionary<int, HashSet<Node>>?, Dictionary<Node, int>?) FillMissing(Dictionary<Point, Node> nodes, Dictionary<int, HashSet<Node>> nodesByColor, Dictionary<Node, int> colorsByNode, Point start, Point previous, bool isStart)
    {
        if (nodes[start].NodeType == '.')
        {
            // Console.WriteLine($"Filling missing from {start}");
            // WriteBoardToConsole(nodes, GetSize(nodes));

            HashSet<char> validTypes = nodes[start].ValidTypes(nodes);
            foreach (var type in validTypes)
            {
                Dictionary<int, HashSet<Node>> nextNBC = nodesByColor.ToDictionary(kvp => kvp.Key, kvp => new HashSet<Node>(kvp.Value));
                Dictionary<Node, int> nextCBN = new Dictionary<Node, int>(colorsByNode);
                nodes[start].NodeType = type;
                var color = nodes[start].CalcColor(nodes, nextNBC, nextCBN);
                if (nextNBC[0].Count == 0)
                {
                    return (nextNBC, nextCBN);
                }
                else if (color == -1)
                {
                    nodes[start].NodeType = '.';
                    return (null, null);
                }
                (var retNBC, var retCBN) = FillMissing(nodes, nextNBC, nextCBN, start, previous, false);
                if (retNBC is null)
                {
                    continue;
                }
                return (retNBC, retCBN);
            }
            nodes[start].NodeType = '.';
            return (null, null);
        }
        var connections = TypeForceConnects[nodes[start].NodeType].ToList();
        foreach (var direction in connections)
        {
            Point next = direction switch
            {
                Directions.Up => new Point(start.X, start.Y - 1),
                Directions.Down => new Point(start.X, start.Y + 1),
                Directions.Left => new Point(start.X - 1, start.Y),
                Directions.Right => new Point(start.X + 1, start.Y),
                _ => throw new NotImplementedException(),
            };
            if (next.Equals(previous))
            {
                continue;
            }
            //Console.WriteLine($"Move from {nodes[start].NodeType} to {nodes[next].NodeType}");
            return FillMissing(nodes, nodesByColor, colorsByNode, next, start, false);
        }
        return (null, null);
    }

    private void WriteColorsBoardToConsole(Dictionary<Node, int> nodes, Point size)
    {
        var nodesByPosition = nodes.Keys.ToDictionary(node => node.Position);
        var width = nodes.Values.Max().ToString().Length;
        var blank = new string(' ', width);
        for (var y = 0; y <= size.Y; y++)
        {
            for (var x = 0; x <= size.X; x++)
            {
                var node = nodesByPosition[new Point(x, y)];
                var color = node.NodeType is '#' or '.'
                    ? blank
                    : nodes[node].ToString($"D{width}");
                Console.Write($"[{color}]");
            }
            Console.WriteLine();
        }
    }

    private void WriteBoardToConsole(Dictionary<Point, Node> nodes, Point size)
    {
        for (var y = 0; y <= size.Y; y++)
        {
            for (var x = 0; x <= size.X; x++)
            {
                Console.Write(nodes[new Point(x, y)].NodeType);
            }
            Console.WriteLine();
        }
    }

    private (Dictionary<int, HashSet<Node>>, Dictionary<Node, int>) ColorNodes(Dictionary<Point, Node> nodes, Point size)
    {
        Dictionary<int, HashSet<Node>> nodesByColor = new Dictionary<int, HashSet<Node>> { [0] = nodes.Values.ToHashSet() };
        Dictionary<Node, int> colorsByNode = nodes.Values.ToDictionary(n => n, n => 0);
        for (var y = 0; y <= size.Y; y++)
        {
            for (var x = 0; x <= size.X; x++)
            {
                var node = nodes[new Point(x, y)];
                if (node.NodeType != '.' && node.NodeType != '#')
                {
                    node.CalcColor(nodes, nodesByColor, colorsByNode);
                }
                else if (node.NodeType == '#')
                {
                    colorsByNode[node] = -1;
                    nodesByColor[0].Remove(node);
                    nodesByColor[-1] = nodesByColor.GetValueOrDefault(-1, new HashSet<Node>());
                    nodesByColor[-1].Add(node);
                }
            }
        }
        return (nodesByColor, colorsByNode);
    }
}
