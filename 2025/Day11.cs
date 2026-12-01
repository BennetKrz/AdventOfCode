namespace AdventOfCode._2025;

public class Day11 : AdventBase
{
    private readonly List<string> input;
    private const string OUT = "out";
    
    public Day11() : base(2025, 11)
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        long count = 0;
        /*
        const string start = "you";
        Dictionary<string, List<string>> graph = ParseInput();

        Stack<string> stack = [];
        stack.Push(start);

        while (stack.TryPop(out string key))
        {
            if (key == OUT)
            {
                count++;
                continue;
            }
            var nextPossible = graph[key];
            nextPossible.ForEach(stack.Push);
        }
        */
        return count;
    }

    private Dictionary<string, List<string>> ParseInput()
    {
        Dictionary<string, List<string>> graph = [];
        foreach (var line in input)
        {
            graph.Add(line.Split(":")[0], [.. line.Split(":")[1].Trim().Split(" ")]);
        }

        return graph;
    }

    public override long PartTwo()
    {
        long count = 0;
        long i = 0;
        
        const string start = "svr";
        Dictionary<string, List<string>> graph = ParseInput();

        Stack<(string, bool, bool)> stack = [];
        stack.Push((start, false, false));

        while (stack.TryPop(out (string, bool, bool) key))
        {
            if (key.Item1 == OUT)
            {
                if (key.Item2 && key.Item3)
                {
                    count++;
                }
                continue;
            }
            var nextPossible = graph[key.Item1];
            var dac = key.Item1 == "dac" || key.Item2;
            var fft = key.Item1 == "fft" || key.Item3;
            foreach (var next in nextPossible)
            {
                stack.Push((next, dac, fft));
            }

            if (i++ % 100_000_000 == 0)
            {
                Console.WriteLine(i);
            }
        }
        
        return count;
    }
}