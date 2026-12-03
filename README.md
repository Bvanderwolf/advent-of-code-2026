# Advent of Code 2026 — C#

My workspace for Advent of Code 2026. I write the puzzle solutions and tests myself.

AI was used only for project setup. All puzzle solutions and puzzle-specific tests are my own work.

## Getting started

Use a .NET 10 SDK compatible with `global.json` and run the application from the project directory:

```sh
dotnet run
```

The menu lists the days you have created. Select a day number, then choose **1** to run part 1, **2** to run part 2, or **3** to run all its tests. Press **B** to go back or **Q** to exit from the main menu. The CLI menu is in Dutch.

Choose **N** to add a day from **1 through 24**. Existing day directories are never overwritten. The new day appears in the menu immediately, and both its application and test projects are added to the solution.

## Day structure

For example, day 1 has the following structure:

```text
Days/Day01/
  Day01.cs
  Day01.csproj
  Input.txt
  Notes.md
  Tests/
    Day01.Tests.csproj
```

New days contain empty public `Part1(string input)` and `Part2(string input)` methods. The `Main(string[] args)` entry point selects the part (default: 1), reads all of `Input.txt`, and passes the text unchanged: spaces, blank lines, and line endings are preserved. Put your puzzle input in `Days/Day01/Input.txt`. The file is copied to the output directory during the build, so running the application directly from a different working directory also works.

Each new day gets an empty `Input.txt` and a `Notes.md` file for notes. Input files are excluded from version control; recreate them yourself after a fresh checkout. Notes can be committed.

Write your own code in `Part1(string input)` and `Part2(string input)`. Day 1 keeps the existing `Start(string input)` method, which is called by `Part1`. Add your xUnit test files to `Tests/`; the test project already references the day project and imports `Xunit`. Tests can pass an input string directly to either part method.

Until you add your own tests, the test runner reports that no tests were found. The first test run requires internet access to download the NuGet packages.

Running a day from the menu rebuilds the selected project when needed. Each day is a separate project, so a compilation error in another day does not block the menu or the selected day. When launched through the menu, the working directory is always the repository root, keeping relative paths to `Inputs/` usable. Personal input files in `Inputs/` are excluded from version control as well.

You can also run a day or its tests directly:

```sh
dotnet run --project Days/Day01/Day01.csproj -- 1
dotnet run --project Days/Day01/Day01.csproj -- 2
dotnet test Days/Day01/Tests/Day01.Tests.csproj
```

`Cli/` contains the menu and project setup code. Open `AdventOfCode2026.slnx` to load all created projects in your IDE.
