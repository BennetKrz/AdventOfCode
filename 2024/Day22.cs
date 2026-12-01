namespace AdventOfCode._2024;

public class Day22 : AdventBase
{
    private readonly List<string> input;
    
    public Day22() : base(2024, 22)
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        long result = 0;
        foreach (var s in input)
        {
            long n = long.Parse(s);
            for (int i = 0; i < 2000; i++)
            {
                n = NextNumber(n);
            }

            result += n;
        }
        return result;
    }

    private long NextNumber(long n)
    {
        const long prune = 16777216;
        long n1 = n * 64;
        n ^= n1;
        n %= prune;

        long n2 = n / 32;
        n ^= n2;
        n %= prune;

        long n3 = n * 2048;
        n ^= n3;
        n %= prune;

        return n;
    }
}