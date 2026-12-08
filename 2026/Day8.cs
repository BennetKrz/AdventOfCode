namespace AdventOfCode._2026;

public class Day8 : AdventBase
{
    private readonly List<string> input;

    public Day8() : base(2026, int.Parse(nameof(Day8)[3..]))
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        string seed = input[0].Split(" ")[1];
        long start = long.Parse(input[1].Split(" ")[2]);
        int length = int.Parse(input[2].Split(" ")[2]);

        string password = seed;
        int n = 1;
        while (password.Length < start + length)
        {
            password = GetNext(password, n++);
        }
        
        Console.WriteLine(password[((int)start - 1 )..((int)start + length - 1)]);
        return long.MinValue;
    }

    public override long PartTwo()
    {
        string seed = input[0].Split(" ")[1];
        long start = long.Parse(input[1].Split(" ")[2]) + 100_000_000_000_000;
        int length = int.Parse(input[2].Split(" ")[2]);

        long nRequiredMinusOne = 14_142_135;
        long nRequiredPlusOne = 14_142_136;
        long saveLength = nRequiredMinusOne * 2;
        
        string password = seed;
        int n = 1;
        while (password.Length <= saveLength)
        {
            password = GetNext(password, saveLength, n++);
        }

        long min = (nRequiredMinusOne * (nRequiredMinusOne + 1) / 2) + seed.Length;
        long diff = start - min - 1;

        var r = password[((int)nRequiredPlusOne - 1)..((int)nRequiredPlusOne + (int)nRequiredPlusOne - 1)].ToCharArray();
        Array.Reverse(r);
        string result = new string(r[(int)diff..((int)diff + length)]);
        
        Console.WriteLine(result);
        return long.MinValue;
    }

    private string GetNext(string password, int n)
    {
        char[] letters = password[(n - 1)..(n + n - 1)].ToCharArray();
        Array.Reverse(letters);
        password += new String(letters);
        return password;
    }
    
    private string GetNext(string password, long saveLength, int n)
    {
        if (password.Length <= saveLength)
        {
            char[] letters = password[(n - 1)..(n + n - 1)].ToCharArray();
            Array.Reverse(letters);
            password += new String(letters);
        }
        
        return password;
    }
}