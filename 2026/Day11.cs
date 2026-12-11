namespace AdventOfCode._2026;

public class Day11 : AdventBase
{
    private readonly List<string> input;

    public Day11() : base(2026, int.Parse(nameof(Day11)[3..]))
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        long accu = 2026;
        foreach (var instruction in input)
        {
            var parts = instruction.Split(" ");
            if (parts.Length > 4)
            {
                if (parts[^2] == ">")
                {
                    if (accu <= long.Parse(parts[^1]))
                    {
                        continue;
                    }
                } else if (parts[^2] == "<")
                {
                    if (accu >= long.Parse(parts[^1]))
                    {
                        continue;
                    }
                }
            }
            if (parts[3] == "-")
            {
                accu = long.Parse(parts[2]) - accu;
            }
            else
            {
                accu += long.Parse(parts[4]);
            }
        }
        return accu;
    }

    public override long PartTwo()
    {
        return base.PartTwo();
    }
}