namespace AdventOfCode._2025;

public class Day11 : AdventBase
{
    private readonly List<string> input;
    
    public Day11() : base(2025, 11)
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        long count = 0;
        
        const string start = "you";
        Dictionary<string, List<string>> graph = ParseInput();

        Stack<string> stack = [];
        stack.Push(start);

        while (stack.TryPop(out string key))
        {
            if (key == "out")
            {
                count++;
                continue;
            }
            var nextPossible = graph[key];
            nextPossible.ForEach(stack.Push);
        }
        
        return count;
    }

    private Dictionary<string, List<string>> ParseInput()
    {
        Dictionary<string, List<string>> graph = [];
        foreach (var line in input)
        {
            var key = line.Split(":")[0];
            var outputs = line.Split(":")[1].Trim().Split(" ");
            if (!graph.ContainsKey(key))
            {
                graph.Add(key, [.. outputs]);
            }
            else
            {
                throw new Exception("Unexpected, key should not be a duplicate");
            }
        }

        return graph;
    }

    public override long PartTwo()
    {
        return long.MinValue;
    }
}