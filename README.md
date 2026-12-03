# Advent of Code 2026 — C#

This repository is my workspace for solving Advent of Code 2026 in C#. I write the puzzle solutions myself as a way to practise programming and problem solving.

The project is a .NET 10 console application. It currently contains the initial project setup, with an empty `Program.cs` ready for the first solution.

## Repository structure

- `AdventOfCode2026.slnx` — solution file for opening the project in a C# IDE.
- `AdventOfCode2026.csproj` — console application configuration targeting .NET 10.
- `Program.cs` — application entry point, currently empty.
- `Inputs/` — personal puzzle inputs, excluded from version control.
- `global.json` — .NET SDK version and roll-forward configuration.

## Requirements

The project requires a compatible .NET 10 SDK, as configured in `global.json`.
Once an entry point has been implemented, run the application from the repository root with:

```sh
dotnet run
```

Running from the repository root allows relative paths to refer to files in `Inputs/`.
