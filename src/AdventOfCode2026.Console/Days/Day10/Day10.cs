using Point = AdventOfCode2026.Days.Day09.Point;
namespace AdventOfCode2026.Days;

public class Day10 : IDay
{
    private static readonly Dictionary<char, Point> Directions = new Dictionary<char, Point>
            {
                {'U', new Point(0, -1)},
                {'D', new Point(0, 1)},
                {'L', new Point(-1, 0)},
                {'R', new Point(1, 0)}
            };

    public static List<string> ExtractMazes(string input)
    {
        return input.Split("\r\n\r\n").ToList();
    }

    public class Node
    {
        public Point Pos { get; }
        public HashSet<Node> Neighbours { get; } = new HashSet<Node>();
        public int X => Pos.X;
        public int Y => Pos.Y;
        public int RobotId { get; set; }
        public bool IsRobot = false;
        public bool IsStation = false;
        public Node(Point position, char nodeType, int robotId)
        {
            Pos = position;
            switch (nodeType)
            {
                case '@':
                    IsRobot = true;
                    RobotId = robotId;
                    break;
                case 'S':
                    IsStation = true;
                    break;
            }
        }
    }
    public class Maze
    {
        private string MazeField;
        public Dictionary<int, HashSet<Node>> RobotDomains { get; } = new Dictionary<int, HashSet<Node>>();
        public Dictionary<int, Node> Robots = new Dictionary<int, Node>();
        public Dictionary<int, Node> Stations = new Dictionary<int, Node>();
        public Dictionary<Point, Node> NodesByPosition { get; } = new Dictionary<Point, Node>();

        public Maze(string input)
        {
            var lines = input.Lines();
            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    char nodeType = lines[y][x];
                    if (nodeType == '@')
                    {
                        int robotId = Robots.Count;
                        var robotNode = new Node(new Point(x, y), nodeType,robotId);
                        NodesByPosition[new Point(x, y)] = robotNode;
                        Robots[robotId] = robotNode;
                        if (!RobotDomains.ContainsKey(robotId))
                        {
                            RobotDomains[robotId] = new HashSet<Node>();
                        }
                        RobotDomains[robotId].Add(robotNode);
                    }
                    else if (nodeType == 'S')
                    {
                        var stationNode = new Node(new Point(x, y), nodeType, -1);
                        NodesByPosition[new Point(x, y)] = stationNode;
                    }
                    else if (nodeType == '.')
                    {
                        var emptyNode = new Node(new Point(x, y), nodeType, -1);
                        NodesByPosition[new Point(x, y)] = emptyNode;
                    }
                }
            }
            foreach (var robot in Robots.Values)
            {
                BuildRobotDomain(robot);
            }
        }

        private void BuildRobotDomain(Node robot)
        {
            List<Point> directions = new List<Point> { new Point(0, -1), new Point(0, 1), new Point(-1, 0), new Point(1, 0) };
            foreach (var dir in directions)
            {
                Point currentPos = robot.Pos;
                currentPos = new Point(currentPos.X + dir.X, currentPos.Y + dir.Y);
                if (!NodesByPosition.ContainsKey(currentPos))
                {
                    continue;
                }
                var nextNode = NodesByPosition[currentPos];
                if (RobotDomains[robot.RobotId].Contains(nextNode))
                {
                    continue;
                }
                nextNode.RobotId = robot.RobotId;
                RobotDomains[robot.RobotId].Add(nextNode);
                robot.Neighbours.Add(nextNode);
                if (nextNode.IsStation)
                {
                    Stations[robot.RobotId] = nextNode;
                }
                BuildRobotDomain(nextNode);
            }
        }
        public HashSet<Node> ShortestPathFromRobotToStation(int RobotId)
        {
            if (!Robots.ContainsKey(RobotId) || !Stations.ContainsKey(RobotId))
            {
                return new HashSet<Node>();
            }
            var startNode = Robots[RobotId];
            var targetNode = Stations[RobotId];
            Queue<Node> queue = new Queue<Node>();
            Dictionary<Node, Node> cameFrom = new Dictionary<Node, Node>();
            HashSet<Node> visited = new HashSet<Node>();
            queue.Enqueue(startNode);
            visited.Add(startNode);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current == targetNode)
                {
                    break;
                }
                foreach (var neighbor in current.Neighbours)
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                        cameFrom[neighbor] = current;
                    }
                }
            }
            HashSet<Node> path = new HashSet<Node>();
            var node = targetNode;
            while (node != null && cameFrom.ContainsKey(node))
            {
                path.Add(node);
                node = cameFrom[node];
            }
            //path.Add(startNode); // Include the start node in the path
            return path;
        }
        public string ShortestBroadcastPath()
        {
            var robotIds = Robots.Keys.OrderBy(id => id).ToArray();
            var startPositions = robotIds.Select(id => Robots[id]).ToArray();
            var targets = robotIds.Select(id => Stations.TryGetValue(id, out var station)
                ? station
                : throw new InvalidOperationException($"Robot {id} has no reachable station.")).ToArray();

            string StateKey(Node[] positions) => string.Join(';', positions.Select(node => $"{node.X},{node.Y}"));

            var startKey = StateKey(startPositions);
            var queue = new Queue<(Node[] Positions, string Key)>();
            var visited = new HashSet<string> { startKey };
            var cameFrom = new Dictionary<string, (string Previous, char Direction)>();
            queue.Enqueue((startPositions, startKey));

            while (queue.Count > 0)
            {
                var (positions, key) = queue.Dequeue();
                if (positions.SequenceEqual(targets))
                {
                    var path = new List<char>();
                    while (cameFrom.TryGetValue(key, out var step))
                    {
                        path.Add(step.Direction);
                        key = step.Previous;
                    }
                    path.Reverse();
                    return new string(path.ToArray());
                }

                foreach (var (direction, offset) in Directions)
                {
                    var nextPositions = new Node[positions.Length];
                    for (int i = 0; i < positions.Length; i++)
                    {
                        var current = positions[i];
                        nextPositions[i] = current;
                        if (current == targets[i])
                        {
                            continue;
                        }

                        var nextPosition = new Point(current.X + offset.X, current.Y + offset.Y);
                        if (NodesByPosition.TryGetValue(nextPosition, out var nextNode)
                            && RobotDomains[robotIds[i]].Contains(nextNode))
                        {
                            nextPositions[i] = nextNode;
                        }
                    }

                    var nextKey = StateKey(nextPositions);
                    if (visited.Add(nextKey))
                    {
                        cameFrom[nextKey] = (key, direction);
                        queue.Enqueue((nextPositions, nextKey));
                    }
                }
            }

            throw new InvalidOperationException("No broadcast path reaches all robot stations.");
        }
    }

    public string Part1(string input)
    {
        var mazes = ExtractMazes(input);
        long totalInstructions = 1;
        foreach (var maze in mazes)
        {
            long mazeInstructions = 0;
            var mazeObj = new Maze(maze);
            foreach (var robotId in mazeObj.Robots.Keys)
            {
                var path = mazeObj.ShortestPathFromRobotToStation(robotId);
                mazeInstructions += path.Count;
            }
            totalInstructions *= mazeInstructions;
        }
        return totalInstructions.ToString();
    }

    public string Part2(string input)
    {
        var mazes = ExtractMazes(input);
        long totalInstructions = 1;
        foreach (var maze in mazes)
        {
            var mazeObj = new Maze(maze);
            totalInstructions *= mazeObj.ShortestBroadcastPath().Length;
        }
        return totalInstructions.ToString();
    }
}
