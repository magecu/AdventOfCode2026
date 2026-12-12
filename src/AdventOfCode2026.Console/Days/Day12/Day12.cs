using System.ComponentModel.Design.Serialization;

namespace AdventOfCode2026.Days;

public class Day12 : IDay
{
    public enum Paths
    {
        UD,
        LR,
        UL,
        UR,
        DL,
        DR
    }

    public class Room
    {
        public char Id { get; }
        public string Walls { get; }
        public string Expansions { get; }
        public int ExpansionWidth { get; }
        public HashSet<char> RoomTypes { get; }
        /// <summary>Shortest dot counts including both endpoints; unavailable paths are omitted.</summary>
        public Dictionary<Paths, long> TravelCost { get; } = new();

        public Room(char id, string walls, string expansions)
        {
            Id = id;
            Walls = ParseWalls(walls);
            Expansions = expansions;
            ExpansionWidth = Walls.Lines()[0].Length;
            RoomTypes = expansions.ToCharArray().Distinct().ToHashSet();
        }
        public Room(char id, string expansions, Dictionary<Paths, long> travelCost, int? expansionWidth = null)
        {
            ArgumentNullException.ThrowIfNull(expansions);
            ArgumentNullException.ThrowIfNull(travelCost);
            ExpansionWidth = expansionWidth ?? (int)Math.Sqrt(expansions.Length);
            if (ExpansionWidth <= 0 || expansions.Length % ExpansionWidth != 0
                || (expansionWidth is null && ExpansionWidth * ExpansionWidth != expansions.Length))
            {
                throw new ArgumentException("Expansions must form a nonempty grid; specify its width for a nonsquare grid.", nameof(expansions));
            }
            Id = id;
            Walls = string.Empty;
            Expansions = expansions;
            RoomTypes = expansions.ToCharArray().Distinct().ToHashSet();
            TravelCost = travelCost;
        }
        private string ParseWalls(string walls)
        {
            ArgumentNullException.ThrowIfNull(walls);
            var rows = walls.Lines();
            if (rows[0].Length == 0
                || rows.Any(row => row.Length != rows[0].Length || row.Any(c => c is not ('.' or '#'))))
            {
                throw new ArgumentException("Walls must be a nonempty rectangular grid containing only '.' and '#'.", nameof(walls));
            }

            var up = (Row: 0, Column: rows[0].Length / 2);
            var down = (Row: rows.Length - 1, Column: rows[0].Length / 2);
            var left = (Row: rows.Length / 2, Column: 0);
            var right = (Row: rows.Length / 2, Column: rows[0].Length - 1);
            (Paths Path, (int Row, int Column) Start, (int Row, int Column) End)[] paths =
            [
                (Paths.UD, up, down),
                (Paths.LR, left, right),
                (Paths.UL, up, left),
                (Paths.UR, up, right),
                (Paths.DL, down, left),
                (Paths.DR, down, right)
            ];
            (int Row, int Column)[] offsets = [(-1, 0), (1, 0), (0, -1), (0, 1)];
            foreach (var group in paths.GroupBy(path => path.Start))
            {
                var start = group.Key;
                if (rows[start.Row][start.Column] != '.')
                {
                    continue;
                }

                var distances = new Dictionary<(int Row, int Column), long> { [start] = 0 };
                var queue = new Queue<(int Row, int Column)>();
                queue.Enqueue(start);
                while (queue.TryDequeue(out var current))
                {
                    foreach (var offset in offsets)
                    {
                        var next = (Row: current.Row + offset.Row, Column: current.Column + offset.Column);
                        if (next.Row >= 0 && next.Row < rows.Length
                            && next.Column >= 0 && next.Column < rows[next.Row].Length
                            && rows[next.Row][next.Column] == '.'
                            && distances.TryAdd(next, distances[current] + 1))
                        {
                            queue.Enqueue(next);
                        }
                    }
                }

                foreach (var path in group)
                {
                    if (distances.TryGetValue(path.End, out var distance))
                    {
                        TravelCost[path.Path] = distance + 1;
                    }
                }
            }

            return walls;
        }

    }

    public Dictionary<char, Room> ParseRooms(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var rooms = new Dictionary<char, Room>();
        var blocks = input.Blocks()
            .Select(block => block.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray())
            .Where(block => block.Length > 0)
            .ToArray();
        if (blocks.Length % 3 != 0)
        {
            throw new ArgumentException("Each room must have a header, an expansion grid, and a wall grid separated by blank lines.", nameof(input));
        }
        for (int i = 0; i < blocks.Length; i += 3)
        {
            var header = blocks[i][0];
            if (blocks[i].Length != 1
                || !header.StartsWith("Room \"", StringComparison.Ordinal)
                || !header.EndsWith("\":", StringComparison.Ordinal)
                || header.Length <= 8)
            {
                throw new ArgumentException($"Invalid room header: {header}", nameof(input));
            }
            var id = header[6];
            var expansionRows = blocks[i + 1];
            var wallRows = blocks[i + 2];
            var width = expansionRows[0].Length;
            if (expansionRows.Length != wallRows.Length
                || expansionRows.Any(row => row.Length != width)
                || wallRows.Any(row => row.Length != width || row.Any(c => c is not ('.' or '#'))))
            {
                throw new ArgumentException($"Room '{id}' must have rectangular grids of matching dimensions, with only '.' and '#' in its walls.", nameof(input));
            }
            if (!rooms.TryAdd(id, new Room(id, string.Join("\n", wallRows), string.Concat(expansionRows))))
            {
                throw new ArgumentException($"Duplicate room ID: {id}", nameof(input));
            }
        }
        return rooms;
    }

    const int Expansions = 8;

    public string Part1(string input)
    {

        Dictionary<char, Room> baseRooms = ParseRooms(input);
        Dictionary<int,Dictionary<char, Room>> roomsPerLevel = [];
        roomsPerLevel[0] = baseRooms;
        for (int level = 1; level <= Expansions; level++)
        {
            CalcRoomsForLevel(roomsPerLevel, level);
        }


        return (ShortestPaths(roomsPerLevel, 'T', roomsPerLevel.Keys.Max())[Paths.LR]-1).ToString();
    }

    private void CalcRoomsForLevel(Dictionary<int, Dictionary<char, Room>> roomsPerLevel, int level)
    {
        roomsPerLevel[level] = new Dictionary<char, Room>();
        foreach (Room room in roomsPerLevel[level - 1].Values)
        {
            roomsPerLevel[level][room.Id] = new Room(room.Id, room.Expansions,
                ShortestPaths(roomsPerLevel, room.Id, level - 1), room.ExpansionWidth);
        }
    }

    /// <summary>Finds reachable undirected boundary connections as dot counts using room costs from the specified level.</summary>
    public Dictionary<Paths, long> ShortestPaths(Dictionary<int, Dictionary<char, Room>> roomsPerLevel, char roomId, int level)
    {
        ArgumentNullException.ThrowIfNull(roomsPerLevel);
        var rooms = roomsPerLevel[level];
        var room = rooms[roomId];
        int width = room.ExpansionWidth;
        if (room.Expansions.Length == 0 || room.Expansions.Length % width != 0)
        {
            throw new ArgumentException($"Room '{roomId}' must have a nonempty rectangular expansion grid.", nameof(roomsPerLevel));
        }
        int height = room.Expansions.Length / width;
        var tiles = room.Expansions.Select(id => rooms[id]).ToArray();
        foreach (var id in room.RoomTypes)
        {
            if (rooms[id].TravelCost.Any(cost => !Enum.IsDefined(cost.Key) || cost.Value <= 0))
            {
                throw new ArgumentException($"Room '{id}' must have valid paths with positive dot counts.", nameof(roomsPerLevel));
            }
        }

        (Paths Path, char From, char To)[] connections =
        [
            (Paths.UD, 'U', 'D'),
            (Paths.LR, 'L', 'R'),
            (Paths.UL, 'U', 'L'),
            (Paths.UR, 'U', 'R'),
            (Paths.DL, 'D', 'L'),
            (Paths.DR, 'D', 'R')
        ];
        var result = new Dictionary<Paths, long>();
        foreach (var group in connections.GroupBy(connection => connection.From))
        {
            var distances = new Dictionary<(int Row, int Column, char Side), long>();
            var queue = new PriorityQueue<(int Row, int Column, char Side), long>();
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    if (OnBoundary(row, column, group.Key))
                    {
                        Relax((row, column, group.Key), 0);
                    }
                }
            }

            while (queue.TryDequeue(out var current, out var distance))
            {
                if (distances[current] != distance)
                {
                    continue;
                }
                foreach (var connection in group)
                {
                    if (current.Side == connection.To && OnBoundary(current.Row, current.Column, connection.To))
                    {
                        result.TryAdd(connection.Path, distance);
                    }
                }

                var costs = tiles[current.Row * width + current.Column].TravelCost;
                foreach (var connection in connections)
                {
                    if (!costs.TryGetValue(connection.Path, out var cost))
                    {
                        continue;
                    }
                    if (current.Side == connection.From)
                    {
                        Relax((current.Row, current.Column, connection.To), checked(distance + cost));
                    }
                    else if (current.Side == connection.To)
                    {
                        Relax((current.Row, current.Column, connection.From), checked(distance + cost));
                    }
                }

                var next = current.Side switch
                {
                    'U' => (Row: current.Row - 1, Column: current.Column, Side: 'D'),
                    'D' => (Row: current.Row + 1, Column: current.Column, Side: 'U'),
                    'L' => (Row: current.Row, Column: current.Column - 1, Side: 'R'),
                    'R' => (Row: current.Row, Column: current.Column + 1, Side: 'L'),
                    _ => throw new InvalidOperationException($"Unknown doorway: {current.Side}")
                };
                if (next.Row >= 0 && next.Row < height && next.Column >= 0 && next.Column < width)
                {
                    // Both doorway dots are already included in the room traversal costs.
                    Relax(next, distance);
                }
            }

            void Relax((int Row, int Column, char Side) state, long distance)
            {
                if (!distances.TryGetValue(state, out var previous) || distance < previous)
                {
                    distances[state] = distance;
                    queue.Enqueue(state, distance);
                }
            }
        }
        return result;

        bool OnBoundary(int row, int column, char side) => side switch
        {
            'U' => row == 0,
            'D' => row == height - 1,
            'L' => column == 0,
            'R' => column == width - 1,
            _ => throw new InvalidOperationException($"Unknown boundary: {side}")
        };
    }


    public string Part2(string input) => "COMPLETED";
}
