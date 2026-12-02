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

        int dist = 0;
        Position cur = Position.Red;
        while (groups.Any(x => x.Value > 0))
        {
            int d = FindMaxDist(cur, groups, out Position next);
            dist += d;
            groups[next]--;
            int remaining = groups[next];
            groups[next] = 0;
            dist += remaining * 6;
            cur = next;
        }

        return dist;
    }

    private int FindMaxDist(Position cur, Dictionary<Position, int> groups, out Position next)
    {
        var max = groups
            .Where(x => x.Value > 0)
            .Select(x => (position: x.Key, dist: Distance(cur, x.Key)))
            .MaxBy(x => x.dist);
        next = max.position;
        return max.dist;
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