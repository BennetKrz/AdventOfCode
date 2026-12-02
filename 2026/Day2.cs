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