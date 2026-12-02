namespace AdventOfCode._2026;

public class Day2 : AdventBase
{
    private readonly string input;

    public Day2() : base(2026, 2)
    {
        input = base.InputOneLine;
    }

    public override long PartOne()
    {
        long dist = 0;
        Position cur = Position.Red;
        foreach (var c in input)
        {
            Position next = c.ToPosition();
            dist += Distance(cur, next);
            cur = next;
        }
        return dist;
    }

    public override long PartTwo()
    {
        var groups = input
            .Select(c => c.ToPosition())
            .GroupBy(c => c)
            .ToDictionary(x => x.Key, x => x.Count());
        int maxDist = groups[Position.Red] * 6 + Distance(Position.Red, Position.Orange) +
                      (groups[Position.Orange] - 1) * 6 + Distance(Position.Orange, Position.Yellow) +
                      (groups[Position.Yellow] - 1) * 6 + Distance(Position.Yellow, Position.Green) +
                      (groups[Position.Green] - 1) * 6 + Distance(Position.Green, Position.Blue) +
                      (groups[Position.Blue] - 1) * 6 + Distance(Position.Blue, Position.Violet) +
                      (groups[Position.Violet] - 1) * 6;
        return maxDist;
    }

    private int Distance(Position state, Position next)
    {
        if (state == next)
        {
            return 6;
        }
        int cur = (int)state;
        int target = (int)next;

        if (cur > target)
        {
            target += 6;
        }

        return target - cur;
    }
}

enum Position
{
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Violet
}

static class PositionExtension
{
    extension(char pos)
    {
        public Position ToPosition() => pos switch
        {
            'r' => Position.Red,
            'o' => Position.Orange,
            'y' => Position.Yellow,
            'g' => Position.Green,
            'b' => Position.Blue,
            'v' => Position.Violet,
            _ => throw new ArgumentOutOfRangeException(nameof(pos), pos, null)
        };
    }
}