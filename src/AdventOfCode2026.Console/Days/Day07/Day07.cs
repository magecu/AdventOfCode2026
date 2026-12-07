namespace AdventOfCode2026.Days;

public class Day07 : IDay
{
    public class Point
    {
        public string Id { get; }
        public int? X { get; set; } = null;
        public int? Y { get; set; } = null;
        public override string ToString() => $"{X},{Y}";
        public bool Calculated => X is not null;
        public bool ReadyForCalculation => Dependencies.Count == 0 && !Calculated;
        public string Definition { get; }
        public HashSet<string> Dependencies = new HashSet<string>();
        public Point(string definition, Dictionary<string, Point> points)
        {
            Definition = definition;
            var parts = definition.Split(" is ");
            Id = parts[0];
            if (definition.Contains("is at"))
            {
                parts = definition.Split(" is at ");
                var coords = parts[1].Split(',');
                X = int.Parse(coords[0]);
                Y = int.Parse(coords[1]);
            }
            else if (definition.Contains("from"))
            {
                parts = definition.Split(" from ");
                Dependencies.Add(parts[1]);
            }
            else if (definition.Contains("from"))
            {
                parts = definition.Split(" from ");
                Dependencies.Add(parts[1]);
            }
            else if (definition.Contains("between"))
            {
                parts = definition.Split(" between ")[1].Split(" and ");
                Dependencies.Add(parts[0]);
                Dependencies.Add(parts[1]);
            }
            else
            {
                throw new Exception($"Unknown point definition: {definition}");
            }
            RemoveDependency(points);
        }
        public void RemoveDependency(Dictionary<string, Point> points)
        {
            Dependencies.RemoveWhere(d => points.ContainsKey(d) && points[d].Calculated);
            if (ReadyForCalculation)
            {
                Calculate(points);
            }
        }

        public void Calculate(Dictionary<string, Point> points)
        {
            if (Definition.Contains(" from "))
            {
                var parts = Definition.Split(" is ")[1].Split(" from ");
                var offset = parts[0].Trim().Split(',');
                var depPoint = points[parts[1]];
                X = depPoint.X + int.Parse(offset[0]);
                Y = depPoint.Y + int.Parse(offset[1]);

            }
            else if (Definition.Contains(" between "))
            {
                var parts = Definition.Split(" between ")[1].Split(" and ");
                var p1 = points[parts[0]];
                var p2 = points[parts[1]];
                X = (p1.X + p2.X) / 2;
                Y = (p1.Y + p2.Y) / 2;
            }
            else
            {
                throw new Exception($"Unknown point definition: {Definition}");
            }
        }
    }

    public static Dictionary<string, Point> CalcPositions(string input)
    {
        var points = new Dictionary<string, Point>();
        foreach (var line in input.Lines())
        {
            var point = new Point(line, points);
            points[point.Id] = point;
            RemoveDependencies(points);
        }
        int oldCaclCount = -1;
        int calclCount = points.Values.Count(p => p.Calculated);
        while (oldCaclCount<calclCount)
        {
            oldCaclCount = calclCount;
            RemoveDependencies(points);
            calclCount = points.Values.Count(p => p.Calculated);
        }
        return points;
    }

    public static void RemoveDependencies(Dictionary<string, Point> points)
    {
        foreach (var point in points.Values)
        {
            if (point.Calculated) continue;
            point.RemoveDependency(points);
        }
    }

    public string Part1(string input) => CalcPositions(input)["SHOVEL"].ToString();

    public string Part2(string input) => CalcPositions(input)["X"].ToString();
}
