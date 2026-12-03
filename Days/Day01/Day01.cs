namespace AdventOfCode2026.Days;

public static class Day01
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
        var ids = input.Split("\n").Select(id => int.Parse(id)).ToArray();
        var countPerId = new OrderedDictionary<int, int>();

        foreach (var id in ids)
        {
            if (countPerId.ContainsKey(id))
            {
                countPerId[id] += 1;
            }
            else
            {
                countPerId.Add(id, 1);
            }
        }

        var topThree = countPerId
            .OrderByDescending(item => item.Value)
            .Take(3)
            .ToArray();
        var result = 1;
        
        foreach (var item in topThree)
            result *= item.Key;

        Console.WriteLine(result);
    }

    public static void Part2(string input)
    {
        var ids = input.Split("\n").Select(id => int.Parse(id)).ToArray();
        var countPerId = new OrderedDictionary<int,int>();

        foreach (var id in ids)
        {
            if (countPerId.ContainsKey(id))
            {
                countPerId[id] += 1;
            }
            else
            {
                countPerId.Add(id, 1);
            }
        }

        var lastThree = countPerId
            .OrderBy(item => item.Value)
            .Take(3)
            .ToArray();
        var result = 1;

        foreach (var item in lastThree)
            result *= item.Key;

        Console.WriteLine(result);
    }
}
