using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests;

public class Day12Tests : DayTestBase<Day12>
{
    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void ParseRooms_ExampleParsesBothGrids(string newline)
    {
        var rooms = Day.ParseRooms(Example.ReplaceLineEndings(newline));

        Assert.Equal(new[] { '2', '9', 'T', 't' }, rooms.Keys.Order());
        var room = rooms['T'];
        Assert.Equal('T', room.Id);
        Assert.Equal("92tt92929tTTt2Tttt2999t9t", room.Expansions);
        Assert.Equal("##.##\n##..#\n..#..\n#...#\n##.##", room.Walls);
        Assert.True(room.RoomTypes.SetEquals(new[] { '9', '2', 't', 'T' }));
        Assert.Equal(7L, room.TravelCost[Day12.Paths.UD]);
        Assert.Equal("t9tt99t2ttt9t9ttt22t9tt29", rooms['t'].Expansions);
        Assert.Equal("92229ttt9tt2tttt9t299tt9t", rooms['9'].Expansions);
        Assert.Equal("92299222t2222t29t22229229", rooms['2'].Expansions);
    }

    [Theory]
    [InlineData(7, 9)]
    [InlineData(19, 19)]
    public void ParseRooms_UsesGridDimensionsForDoorways(int height, int width)
    {
        var expansions = string.Join("\n", Enumerable.Repeat(new string('T', width), height));
        var walls = string.Join("\n", Enumerable.Repeat(new string('.', width), height));

        var room = Assert.Single(Day.ParseRooms($"Room \"T\":\n\n{expansions}\n\n{walls}")).Value;

        Assert.Equal(new string('T', height * width), room.Expansions);
        Assert.Equal(walls, room.Walls);
        Assert.Equal(6, room.TravelCost.Count);
        Assert.Equal((long)height, room.TravelCost[Day12.Paths.UD]);
        Assert.Equal((long)width, room.TravelCost[Day12.Paths.LR]);
        foreach (var path in new[] { Day12.Paths.UL, Day12.Paths.UR, Day12.Paths.DL, Day12.Paths.DR })
        {
            Assert.Equal(height / 2L + width / 2L + 1, room.TravelCost[path]);
        }
    }

    [Fact]
    public void ParseRooms_InputParsesAllLargeRooms()
    {
        var rooms = Day.ParseRooms(Input);

        Assert.Equal(36, rooms.Count);
        Assert.Contains('T', rooms.Keys);
        foreach (var (id, room) in rooms)
        {
            Assert.Equal(id, room.Id);
            Assert.Equal(19 * 19, room.Expansions.Length);
            var rows = room.Walls.Split('\n');
            Assert.Equal(19, rows.Length);
            Assert.All(rows, row => Assert.Equal(19, row.Length));
        }
    }

    [Theory]
    [InlineData("Room T:", ".....", 5)]
    [InlineData("Room \"T\":", "....", 5)]
    [InlineData("Room \"T\":", "....x", 5)]
    [InlineData("Room \"T\":", ".....", 4)]
    public void ParseRooms_InvalidDefinitionThrows(string header, string wallRow, int wallCount)
    {
        var input = header + "\n\n" + string.Join("\n", Enumerable.Repeat("TTTTT", 5))
            + "\n\n" + string.Join("\n", Enumerable.Repeat(wallRow, wallCount));

        var exception = Assert.Throws<ArgumentException>(() => Day.ParseRooms(input));

        Assert.Equal("input", exception.ParamName);
    }

    [Fact]
    public void ParseRooms_DuplicateIdThrows()
    {
        var exception = Assert.Throws<ArgumentException>(() => Day.ParseRooms(Example + "\n" + Example));

        Assert.Equal("input", exception.ParamName);
    }

    [Theory]
    [InlineData(Day12.Paths.UL, 9L)]
    [InlineData(Day12.Paths.UR, 5L)]
    [InlineData(Day12.Paths.UD, 7L)]
    [InlineData(Day12.Paths.LR, 7L)]
    [InlineData(Day12.Paths.DL, 5L)]
    [InlineData(Day12.Paths.DR, 5L)]
    public void Room_TravelCostFindsShortestOrthogonalPaths(Day12.Paths path, long expected)
    {
        var room = new Day12.Room('T', "##.##\r\n##..#\r\n..#..\r\n#...#\r\n##.##", "TtT");

        Assert.Equal(6, room.TravelCost.Count);
        Assert.Equal(expected, room.TravelCost[path]);
    }

    [Fact]
    public void Room_TravelCostOmitsDisconnectedPairs()
    {
        var room = new Day12.Room('t', "##.##\n##..#\n..#..\n#..##\n##.##\n", "t");
        var expected = new Dictionary<Day12.Paths, long>
        {
            [Day12.Paths.UR] = 5,
            [Day12.Paths.DL] = 5
        };

        Assert.Equal(expected.Count, room.TravelCost.Count);
        foreach (var (pair, distance) in expected)
        {
            Assert.Equal(distance, room.TravelCost[pair]);
        }
    }

    [Theory]
    [InlineData("#####\n#####\n#####\n#####\n#####")]
    [InlineData("##.##\n#.###\n.###.\n###.#\n##.##")]
    public void Room_TravelCostDoesNotCrossWallsOrMoveDiagonally(string walls)
    {
        var room = new Day12.Room('T', walls, "T");

        Assert.Empty(room.TravelCost);
    }

    [Fact]
    public void Room_TravelCostAllowsLimitedDoorways()
    {
        var room = new Day12.Room('T', "##.##\n##.##\n##.##\n##.##\n##.##", "T");

        Assert.Single(room.TravelCost);
        Assert.Equal(5L, room.TravelCost[Day12.Paths.UD]);
    }

    [Theory]
    [InlineData("")]
    [InlineData(".....\n....")]
    [InlineData(".....\n.....\n.....\n.....\n....x")]
    public void Room_InvalidWallsThrows(string walls)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Day12.Room('T', walls, "T"));

        Assert.Equal("walls", exception.ParamName);
    }

    [Theory]
    [InlineData(Day12.Paths.UD)]
    [InlineData(Day12.Paths.LR)]
    [InlineData(Day12.Paths.UL)]
    [InlineData(Day12.Paths.UR)]
    [InlineData(Day12.Paths.DL)]
    [InlineData(Day12.Paths.DR)]
    public void ShortestPaths_UsesSelectedLevelAndOmitsUnavailableConnections(Day12.Paths path)
    {
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new()
        {
            [0] = new()
            {
                ['T'] = new('T', "a", travelCost: new()),
                ['a'] = new('a', "a", travelCost: new() { [path] = 100 })
            },
            [3] = new()
            {
                ['T'] = new('T', "a", travelCost: new() { [Day12.Paths.LR] = 999 }),
                ['a'] = new('a', "a", travelCost: new() { [path] = 7 })
            }
        };

        var costs = Day.ShortestPaths(levels, 'T', 3);

        var connection = Assert.Single(costs);
        Assert.Equal(path, connection.Key);
        Assert.Equal(7L, connection.Value);
        Assert.Equal(7L, levels[3]['a'].TravelCost[path]);
        Assert.Equal(999L, levels[3]['T'].TravelCost[Day12.Paths.LR]);
    }

    [Fact]
    public void ShortestPaths_ReturnsAllSixCostsWithoutJoiningDisconnectedDoorways()
    {
        var expected = new Dictionary<Day12.Paths, long>
        {
            [Day12.Paths.UD] = 11,
            [Day12.Paths.LR] = 12,
            [Day12.Paths.UL] = 13,
            [Day12.Paths.UR] = 14,
            [Day12.Paths.DL] = 15,
            [Day12.Paths.DR] = 16
        };
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new()
        {
            [0] = new()
            {
                ['T'] = new('T', "a", travelCost: new()),
                ['a'] = new('a', "a", expected)
            }
        };

        var costs = Day.ShortestPaths(levels, 'T', 0);

        Assert.Equal(6, costs.Count);
        foreach (var (path, cost) in expected)
        {
            Assert.Equal(cost, costs[path]);
        }

        levels[0]['a'] = new('a', "a", travelCost: new() { [Day12.Paths.UD] = 3, [Day12.Paths.LR] = 4 });
        costs = Day.ShortestPaths(levels, 'T', 0);

        Assert.Equal(2, costs.Count);
        Assert.Equal(3L, costs[Day12.Paths.UD]);
        Assert.Equal(4L, costs[Day12.Paths.LR]);
    }

    [Theory]
    [InlineData("aXXbXXcXX", Day12.Paths.UD)]
    [InlineData("abcXXXXXX", Day12.Paths.LR)]
    public void ShortestPaths_CanStartAndFinishAwayFromBoundaryMidpoints(string expansions, Day12.Paths path)
    {
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new()
        {
            [0] = new()
            {
                ['T'] = new('T', expansions, travelCost: new()),
                ['a'] = new('a', "a", travelCost: new() { [path] = 2 }),
                ['b'] = new('b', "b", travelCost: new() { [path] = 3 }),
                ['c'] = new('c', "c", travelCost: new() { [path] = 4 }),
                ['X'] = new('X', "X", travelCost: new())
            }
        };

        var connection = Assert.Single(Day.ShortestPaths(levels, 'T', 0));

        Assert.Equal(path, connection.Key);
        Assert.Equal(9L, connection.Value);
    }

    [Fact]
    public void ShortestPaths_PrefersCheaperDetourAndTraversesConnectionsInBothDirections()
    {
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new()
        {
            [0] = new()
            {
                ['T'] = new('T', "bcdaefXXX", travelCost: new()),
                ['a'] = new('a', "a", travelCost: new() { [Day12.Paths.LR] = 1, [Day12.Paths.UL] = 1 }),
                ['b'] = new('b', "b", travelCost: new() { [Day12.Paths.DR] = 1 }),
                ['c'] = new('c', "c", travelCost: new() { [Day12.Paths.LR] = 1 }),
                ['d'] = new('d', "d", travelCost: new() { [Day12.Paths.DL] = 1 }),
                ['e'] = new('e', "e", travelCost: new() { [Day12.Paths.LR] = 100 }),
                ['f'] = new('f', "f", travelCost: new() { [Day12.Paths.LR] = 1, [Day12.Paths.UR] = 1 }),
                ['X'] = new('X', "X", travelCost: new())
            }
        };

        var costs = Day.ShortestPaths(levels, 'T', 0);

        Assert.Equal(5L, costs[Day12.Paths.LR]);
    }

    [Fact]
    public void ShortestPaths_RectangularGridUsesLongCostsWithoutExtraCrossingSteps()
    {
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new()
        {
            [0] = new()
            {
                ['T'] = new('T', "ab", new(), expansionWidth: 2),
                ['a'] = new('a', "a", travelCost: new() { [Day12.Paths.LR] = 3_000_000_000 }),
                ['b'] = new('b', "b", travelCost: new() { [Day12.Paths.LR] = 4_000_000_000 })
            }
        };

        var connection = Assert.Single(Day.ShortestPaths(levels, 'T', 0));

        Assert.Equal(Day12.Paths.LR, connection.Key);
        Assert.Equal(7_000_000_000L, connection.Value);
    }

    [Fact]
    public void ShortestPaths_BlockedExpansionReturnsNoConnections()
    {
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new()
        {
            [0] = new() { ['T'] = new('T', "TTTT", travelCost: new()) }
        };

        Assert.Empty(Day.ShortestPaths(levels, 'T', 0));
    }

    [Fact]
    public void ShortestPaths_InvalidCostThrows()
    {
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new()
        {
            [0] = new() { ['T'] = new('T', "T", travelCost: new() { [Day12.Paths.LR] = -1 }) }
        };

        var exception = Assert.Throws<ArgumentException>(() => Day.ShortestPaths(levels, 'T', 0));

        Assert.Equal("roomsPerLevel", exception.ParamName);
    }

    [Theory]
    [InlineData(8, 3_886_567L)]
    [InlineData(9, 19_472_201L)]
    public void ShortestPaths_ExampleAcrossLevels(int compositions, long expected)
    {
        Dictionary<int, Dictionary<char, Day12.Room>> levels = new() { [0] = Day.ParseRooms(Example) };
        for (int level = 1; level < compositions; level++)
        {
            levels[level] = levels[level - 1].ToDictionary(pair => pair.Key,
                pair => new Day12.Room(pair.Key, pair.Value.Expansions,
                    Day.ShortestPaths(levels, pair.Key, level - 1), pair.Value.ExpansionWidth));
        }

        var costs = Day.ShortestPaths(levels, 'T', compositions - 1);

        Assert.Equal(expected, costs[Day12.Paths.LR]);
    }

    [Fact]
    public void Part1_Example() => Assert.Equal("19472200", Part1(Example));

    [Fact]
    public void Part2_Example() => Assert.Equal("COMPLETED", Part2(Example));
}
