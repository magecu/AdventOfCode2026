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

## Day 7 solver
Day 7 uses the `Microsoft.Z3` NuGet package to solve both coordinates simultaneously:
`A is at x,y` gives `A-(x,y)=0`, `B is dx,dy from A` gives `B-A-(dx,dy)=0`,
and `D is between E and B` gives `2D-E-B=0`.
All definitions are retained, including multiple definitions of the same point.
Coordinates are exact rationals; integers print as usual and fractions print as `numerator/denominator`.
`CalcPositions` leaves non-unique points uncalculated. Part 1 and Part 2 report an error if their target
is missing or non-unique, and inconsistent constraints are rejected. The supplied example defines
`SHOVEL` but not `X`; Part 2 needs additional constraints defining `X`.

## Coverage
`tests\AdventOfCode2026.Tests\coverage.runsettings` limits Visual Studio code coverage to `AdventOfCode2026.Days`.
Scaffolding, referenced libraries, and generated code are excluded. The test project selects this file
automatically unless another runsettings file is selected manually under Test > Configure Run Settings.
Rerun coverage to apply the filter; existing reports are unchanged.
