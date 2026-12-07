using System.Globalization;
using System.Numerics;
using Microsoft.Z3;

namespace AdventOfCode2026.Days;

public class Day07 : IDay
{
    public readonly record struct Coordinate
    {
        public BigInteger Numerator { get; }
        public BigInteger Denominator { get; }

        internal Coordinate(RatNum value)
        {
            Numerator = value.BigIntNumerator;
            Denominator = value.BigIntDenominator;
        }

        public override string ToString() => Denominator.IsOne
            ? Numerator.ToString(CultureInfo.InvariantCulture)
            : $"{Numerator.ToString(CultureInfo.InvariantCulture)}/{Denominator.ToString(CultureInfo.InvariantCulture)}";
    }

    public sealed class Point
    {
        public string Id { get; }
        public Coordinate? X { get; internal set; }
        public Coordinate? Y { get; internal set; }
        public bool Calculated => X is not null && Y is not null;

        internal Point(string id) => Id = id;

        public override string ToString() => $"{X},{Y}";
    }


    public static Dictionary<string, Point> CalcPositions(string input)
    {
        using Context context = new();
        using Solver solver = context.MkSolver();
        Dictionary<string, (RealExpr X, RealExpr Y)> variables = [];
        RatNum zero = context.MkReal(0);
        RatNum two = context.MkReal(2);

        foreach (string? line in input.Lines())
        {
            var parts = line.Split(" is ");
            var target = GetVariables(parts[0], context, variables);
            var definition = parts[1];
            if (definition.StartsWith("at ", StringComparison.Ordinal))
            {
                var offset = ParseOffset(definition[3..], context);
                AssertZero(context.MkSub(target.X, offset.X), context.MkSub(target.Y, offset.Y), context, solver, zero);
            }
            else if (definition.StartsWith("between ", StringComparison.Ordinal))
            {
                var endpoints = definition[8..].Split(" and ", 2, StringSplitOptions.None);
                if (endpoints.Length != 2)
                {
                    throw new FormatException($"Expected two between endpoints: {line}");
                }
                var first = GetVariables(endpoints[0], context, variables);
                var second = GetVariables(endpoints[1], context, variables);
                AssertZero(context.MkSub(context.MkMul(two, target.X), first.X, second.X),
                    context.MkSub(context.MkMul(two, target.Y), first.Y, second.Y), context, solver, zero);
            }
            else
            {
                var from = definition.Split(" from ", 2, StringSplitOptions.None);
                if (from.Length != 2)
                {
                    throw new FormatException($"Unknown point definition: {line}");
                }
                var offset = ParseOffset(from[0], context);
                var origin = GetVariables(from[1], context, variables);
                AssertZero(context.MkSub(target.X, origin.X, offset.X), context.MkSub(target.Y, origin.Y, offset.Y), context, solver, zero);
            }
        }

        switch (solver.Check())
        {
            case Status.UNSATISFIABLE:
                throw new InvalidOperationException("Inconsistent point constraints.");
            case Status.UNKNOWN:
                throw new InvalidOperationException($"Z3 could not solve the point constraints: {solver.ReasonUnknown}");
        }

        using var model = solver.Model;
        var points = new Dictionary<string, Point>();
        foreach (var (id, variable) in variables)
        {
            var point = new Point(id);
            points.Add(id, point);
            if (model.Evaluate(variable.X, true) is not RatNum x || model.Evaluate(variable.Y, true) is not RatNum y)
            {
                throw new InvalidOperationException($"Z3 did not produce rational coordinates for point {id}.");
            }

            // A model alone may arbitrarily assign coordinates to underdetermined points.
            var alternative = context.MkOr(context.MkNot(context.MkEq(variable.X, x)), context.MkNot(context.MkEq(variable.Y, y)));
            switch (solver.Check(alternative))
            {
                case Status.UNSATISFIABLE:
                    point.X = new Coordinate(x);
                    point.Y = new Coordinate(y);
                    break;
                case Status.UNKNOWN:
                    throw new InvalidOperationException($"Z3 could not determine whether point {id} is unique: {solver.ReasonUnknown}");
            }
        }
        return points;
    }

    private static void AssertZero(ArithExpr x, ArithExpr y, Context context, Solver solver, RatNum zero)
    {
        solver.Assert(context.MkEq(x, zero), context.MkEq(y, zero));
    }

    private static (RatNum X, RatNum Y) ParseOffset(string definition, Context? context)
    {
        var coordinates = definition.Split(',');
        if (coordinates.Length != 2)
        {
            throw new FormatException($"Expected two coordinates: {definition}");
        }
        return (context.MkReal(BigInteger.Parse(coordinates[0], CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)),
            context.MkReal(BigInteger.Parse(coordinates[1], CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)));
    }

    private static (RealExpr X, RealExpr Y) GetVariables(string id, Context? context, Dictionary<string, (RealExpr X, RealExpr Y)>? variables)
    {
        id = id.Trim();
        if (id.Length == 0)
        {
            throw new FormatException("A point identifier cannot be empty.");
        }
        if (!variables.TryGetValue(id, out var value))
        {
            value = (context.MkRealConst($"{id}.x"), context.MkRealConst($"{id}.y"));
            variables.Add(id, value);
        }
        return value;
    }

    private static string GetPosition(string input, string id)
    {
        var points = CalcPositions(input);
        if (!points.TryGetValue(id, out var point))
        {
            throw new InvalidOperationException($"Point {id} is not defined.");
        }
        if (!point.Calculated)
        {
            throw new InvalidOperationException($"Point {id} is not uniquely determined.");
        }
        return point.ToString();
    }

    public string Part1(string input) => GetPosition(input, "SHOVEL");

    public string Part2(string input) => GetPosition(input, "X");
}
