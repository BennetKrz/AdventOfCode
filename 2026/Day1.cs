namespace AdventOfCode._2026;

public class Day1 : AdventBase
{
    private readonly List<String> input;
    
    public Day1() : base(2026, 1)
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        return input.Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Select(x => x.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);
    }

    public override long PartTwo()
    {
        return input.Select(int.Parse)
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Select(x => x.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);
    }
}