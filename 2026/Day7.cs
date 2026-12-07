using System.Diagnostics;
using System.Drawing;

using Point = (long x, long y);

namespace AdventOfCode._2026;

public class Day7 : AdventBase
{
    private readonly List<string> input;

    public Day7() : base(2026, int.Parse(nameof(Day7)[3..]))
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        string line = input.First(x => x.Contains("SHOVEL"));
        var result = GetValueOfLine(line);
        Console.WriteLine(result);
        return long.MinValue;
    }

    public override long PartTwo()
    {
        string line = input.First(x => x.Contains("X"));
        var result = GetValueOfLine(line);
        Console.WriteLine(result);
        return long.MinValue;
    }

    private Point GetValueOfLine(string line)
    {
        if (line.Contains("between"))
        {
            var others = line.Split("between ")[1].Split(" and ");
            Point op1 = GetValueOfLine(input.First(x => x.StartsWith(others[0] + " ")));
            Point op2 = GetValueOfLine(input.First(x => x.StartsWith(others[1] + " ")));

            return ((op1.x + op2.x) / 2, (op1.y + op2.y) / 2);
        }

        if (line.Contains("from"))
        {
            var cords = line.Split(" ")[2].Split(",").Select(long.Parse).ToList();
            string other = line.Split("from ")[1];
            string nextLine = input.First(x => x.StartsWith(other + " "));
            Point value = GetValueOfLine(nextLine);
            
            return (value.x + cords[0], value.y + cords[1]);
        }
        
        if (line.Contains("at"))
        {
            var cords = line.Split(" ")[^1].Split(",");
            return (long.Parse(cords[0]), long.Parse(cords[1]));
        }
        
        throw new UnreachableException();
    }
}