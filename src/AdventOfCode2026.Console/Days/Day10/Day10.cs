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

        /// <summary>
        /// Depth firs coloring of nodes connected to the Robot 
        /// </summary>
        /// <param name="robot">Node where the Robot is located at the start</param>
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

        /// <summary>
        /// Descend trough the distance field from hill to valley
        /// </summary>
        /// <param name="RobotId">Robotid for which to construct path.</param>
        /// <returns>Set of movments from robot to station</returns>
        public string ShortestPathFromRobotToStation(int RobotId)
        {
            var distances = DistancesToStation(RobotId);
            var current = Robots[RobotId];
            var path = new List<char>(distances[current]);
            while (distances[current] > 0)
            {
                foreach (var (direction, offset) in Directions)
                {
                    var nextPosition = new Point(current.X + offset.X, current.Y + offset.Y);
                    if (NodesByPosition.TryGetValue(nextPosition, out var neighbor)
                        && distances.TryGetValue(neighbor, out var distance)
                        && distance == distances[current] - 1)
                    {
                        path.Add(direction);
                        current = neighbor;
                        break;
                    }
                }
            }
            return new string(path.ToArray());
        }

        /// <summary>
        /// Breadth first calculation of distance field from the station
        /// </summary>
        /// <param name="robotId">Id of the robot are to use</param>
        /// <returns>Distance field from station</returns>
        private Dictionary<Node, int> DistancesToStation(int robotId)
        {
            var startNode = Robots[robotId];
            var targetNode = Stations[robotId];
            var distances = new Dictionary<Node, int> { [targetNode] = 0 };
            var queue = new Queue<Node>();
            queue.Enqueue(targetNode);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var offset in Directions.Values)
                {
                    var nextPosition = new Point(current.X + offset.X, current.Y + offset.Y);
                    if (NodesByPosition.TryGetValue(nextPosition, out var neighbor)
                        && RobotDomains[robotId].Contains(neighbor)
                        && distances.TryAdd(neighbor, distances[current] + 1))
                    {
                        queue.Enqueue(neighbor);
                    }
                }
            }

            if (!distances.ContainsKey(startNode))
            {
                throw new InvalidOperationException($"Robot {robotId} has no reachable station.");
            }
            return distances;
        }
        public string ShortestBroadcastPath()
        {
            var robotIds = Robots.Keys.OrderBy(id => id).ToArray();
            var startPositions = robotIds.Select(id => Robots[id]).ToArray();
            var distances = robotIds.Select(DistancesToStation).ToArray();
            var targets = robotIds.Select(id => Stations[id]).ToArray();

            string StateKey(Node[] positions) => string.Join(';', positions.Select(node => $"{node.X},{node.Y}"));

            int RemainingMoves(Node[] positions)
            {
                int remaining = 0;
                for (int i = 0; i < positions.Length; i++)
                {
                    // Robots move together, so the maximum distance is an admissible lower bound.
                    remaining = Math.Max(remaining, distances[i][positions[i]]);
                }
                return remaining;
            }

            var startKey = StateKey(startPositions);
            var queue = new PriorityQueue<(Node[] Positions, string Key, int Cost), (int Estimate, long Order)>();
            var costs = new Dictionary<string, int> { [startKey] = 0 };
            var cameFrom = new Dictionary<string, (string Previous, char Direction)>();
            long order = 0;
            queue.Enqueue((startPositions, startKey, 0), (RemainingMoves(startPositions), order++));

            while (queue.TryDequeue(out var state, out _))
            {
                var (positions, key, cost) = state;
                if (cost != costs[key])
                {
                    continue;
                }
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

                        var nextPosition = new Point(current.X + offset.X, current.Y + offset.Y);
                        if (NodesByPosition.TryGetValue(nextPosition, out var nextNode)
                            && RobotDomains[robotIds[i]].Contains(nextNode))
                        {
                            nextPositions[i] = nextNode;
                        }
                    }

                    var nextKey = StateKey(nextPositions);
                    int nextCost = cost + 1;
                    if (!costs.TryGetValue(nextKey, out var previousCost) || nextCost < previousCost)
                    {
                        costs[nextKey] = nextCost;
                        cameFrom[nextKey] = (key, direction);
                        queue.Enqueue((nextPositions, nextKey, nextCost),
                            (nextCost + RemainingMoves(nextPositions), order++));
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
                mazeInstructions += path.Length;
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
