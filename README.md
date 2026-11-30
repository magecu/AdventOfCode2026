# AdventOfCode2026

TDD practice for Advent of Code 2026 (C#, .NET 11, xUnit v3).

```
src/AdventOfCode2026.Console   console app + Days/DayNN/{DayNN.cs, example.txt, input.txt}
tests/AdventOfCode2026.Tests   DayTestBase<TDay> + DayNNTests
```

## Workflow (red, green, refactor)
1. Paste the puzzle example into `Days/DayNN/example.txt` and the expected answer into `DayNNTests` (replace `"TODO"`).
2. Run the tests (red), implement `Part1`/`Part2` in `DayNN.cs` (green), refactor.
3. Paste your puzzle input into `input.txt` and run the console app.

`Day00` is a fully worked, green sample.

## Run
```
dotnet run --project src/AdventOfCode2026.Console              # latest implemented day, both parts
dotnet run --project src/AdventOfCode2026.Console -- 3 1       # day 3, part 1
dotnet run --project src/AdventOfCode2026.Console -- --interactive
```
Selection priority: CLI args > `AOC_DAY` / `AOC_PART` env vars > latest implemented day. In Visual Studio pick a
launch profile (edit the env vars of "Pick day/part" to choose day/part for F5 debugging).

## Test
```
dotnet test --solution AdventOfCode2026.slnx
```
Days 01-12 start as failing stubs on purpose.