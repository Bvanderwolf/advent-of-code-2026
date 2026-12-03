using System.Diagnostics;
using System.Xml.Linq;

namespace AdventOfCode2026.Cli;

internal sealed class DayMenu
{
    private readonly string root = FindRoot();

    public int Run()
    {
        while (true)
        {
            Console.WriteLine("\nAdvent of Code 2026");
            var days = Enumerable.Range(1, 24)
                .Where(day => File.Exists(DayProject(day)))
                .ToArray();
            foreach (var day in days)
                Console.WriteLine($"{day,2}. Dag {day:00}");
            if (days.Length == 0)
                Console.WriteLine("Er zijn nog geen dagen aangemaakt.");
            Console.WriteLine(" N. Nieuwe dag toevoegen\n Q. Afsluiten");
            Console.Write("Kies een dag of optie: ");
            var choice = ReadChoice();
            if (choice is null or "q")
                return 0;
            try
            {
                if (choice == "n")
                    AddDay();
                else if (int.TryParse(choice, out var day) && days.Contains(day))
                    ShowDay(day);
                else
                    Console.WriteLine("Kies een bestaande dag, N of Q.");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                or System.ComponentModel.Win32Exception or System.Xml.XmlException)
            {
                Console.WriteLine($"De actie kon niet worden voltooid: {exception.Message}");
            }
        }
    }

    private void ShowDay(int day)
    {
        while (true)
        {
            Console.WriteLine($"\nDag {day:00}\n 1. Part 1 uitvoeren\n 2. Part 2 uitvoeren\n 3. Tests draaien\n B. Terug");
            Console.Write("Kies een optie: ");
            switch (ReadChoice())
            {
                case null or "b":
                    return;
                case "1":
                    RunDotnet("run", "--project", DayProject(day), "--", "1");
                    break;
                case "2":
                    RunDotnet("run", "--project", DayProject(day), "--", "2");
                    break;
                case "3":
                    var tests = Path.Combine(DayDirectory(day), "Tests", $"Day{day:00}.Tests.csproj");
                    if (File.Exists(tests))
                        RunDotnet("test", tests);
                    else
                        Console.WriteLine("Voor deze dag ontbreekt het testproject.");
                    break;
                default:
                    Console.WriteLine("Kies 1, 2, 3 of B.");
                    break;
            }
        }
    }

    private void AddDay()
    {
        if (Enumerable.Range(1, 24).All(day => Directory.Exists(DayDirectory(day))))
        {
            Console.WriteLine("Alle 24 dagmappen bestaan al.");
            return;
        }
        Console.Write("Welke dag wil je toevoegen (1–24, B om terug te gaan)? ");
        var choice = ReadChoice();
        if (choice is null or "b")
            return;
        if (!int.TryParse(choice, out var day) || day is < 1 or > 24)
        {
            Console.WriteLine("Voer een dagnummer van 1 t/m 24 in.");
            return;
        }
        var directory = DayDirectory(day);
        if (Directory.Exists(directory) || File.Exists(directory))
        {
            Console.WriteLine("Deze dagmap bestaat al; bestaande bestanden worden niet overschreven.");
            return;
        }
        var name = $"Day{day:00}";
        Directory.CreateDirectory(Path.Combine(directory, "Tests"));
        File.WriteAllText(DayProject(day), """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
              </PropertyGroup>
              <ItemGroup>
                <Compile Remove="Tests/**/*.cs" />
                <None Update="Input.txt" CopyToOutputDirectory="PreserveNewest" />
              </ItemGroup>
            </Project>
            """);
        File.WriteAllText(Path.Combine(directory, $"{name}.cs"), $$"""
            namespace AdventOfCode2026.Days;

            public static class {{name}}
            {
                public static void Main(string[] args)
                {
                    var part = args.Length == 0 ? "1" : args[0];
                    if (args.Length > 1 || part is not ("1" or "2"))
                    {
                        Console.Error.WriteLine("Kies part 1 of 2.");
                        Environment.ExitCode = 1;
                        return;
                    }
                    var input = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Input.txt"));
                    if (part == "1")
                        Part1(input);
                    else
                        Part2(input);
                }

                public static void Part1(string input)
                {
                }

                public static void Part2(string input)
                {
                }
            }
            """);
        File.WriteAllText(Path.Combine(directory, "Input.txt"), string.Empty);
        File.WriteAllText(Path.Combine(directory, "Notes.md"), $"# Dag {day:00}\n\n");
        File.WriteAllText(Path.Combine(directory, "Tests", $"{name}.Tests.csproj"), $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <IsPackable>false</IsPackable>
                <IsTestProject>true</IsTestProject>
              </PropertyGroup>
              <ItemGroup>
                <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
                <PackageReference Include="xunit" Version="2.9.3" />
                <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4">
                  <PrivateAssets>all</PrivateAssets>
                </PackageReference>
                <Using Include="Xunit" />
                <ProjectReference Include="../{{name}}.csproj" />
              </ItemGroup>
            </Project>
            """);
        var solutionPath = Path.Combine(root, "AdventOfCode2026.slnx");
        var solution = XDocument.Load(solutionPath);
        foreach (var path in new[] { $"Days/{name}/{name}.csproj", $"Days/{name}/Tests/{name}.Tests.csproj" })
        {
            if (!solution.Root!.Elements("Project").Any(project => (string?)project.Attribute("Path") == path))
                solution.Root.Add(new XElement("Project", new XAttribute("Path", path)));
        }
        solution.Save(solutionPath);
        Console.WriteLine($"Dag {day:00} aangemaakt in Days/{name}. Schrijf je code in {name}.cs en je tests in Tests/.");
    }

    private void RunDotnet(params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = root,
            UseShellExecute = false
        };
        foreach (var argument in arguments)
            start.ArgumentList.Add(argument);
        using var process = Process.Start(start)
            ?? throw new IOException("Het dotnet-proces kon niet worden gestart.");
        process.WaitForExit();
        Console.WriteLine(process.ExitCode == 0
            ? "Klaar."
            : $"De opdracht is mislukt (exitcode {process.ExitCode}).");
    }

    private string DayDirectory(int day) => Path.Combine(root, "Days", $"Day{day:00}");
    private string DayProject(int day) => Path.Combine(DayDirectory(day), $"Day{day:00}.csproj");
    private static string? ReadChoice() => Console.ReadLine()?.Trim().ToLowerInvariant();

    private static string FindRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AdventOfCode2026.slnx")))
                return directory.FullName;
        }
        throw new DirectoryNotFoundException("Start de CLI vanuit de oorspronkelijke projectmap met dotnet run.");
    }
}
