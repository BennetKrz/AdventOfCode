using System.Diagnostics;

namespace AdventOfCode._2026;

public class Day4 : AdventBase
{
    private readonly List<string> input;

    public Day4() : base(2026, 4)
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        return input.Select(GetInstructionLength).Sum();
    }

    public override long PartTwo()
    {
        return GetInstructionLength(String.Join("", input));
    }

    private int GetInstructionLength(string barCode)
    {
        for (int instructionLength = 1; instructionLength <= barCode.Length; instructionLength++)
        {
            if (RepresentsCode(instructionLength, barCode))
            {
                return instructionLength;
            }
        }
        
        throw new UnreachableException($"State should never occur {barCode}");
    }

    private bool RepresentsCode(int instructionLength, string code)
    {
        for (int i = 0; i < instructionLength; i++)
        {
            char expected = code[i];
            for (int j = i + instructionLength; j < code.Length; j += instructionLength)
            {
                char cur = code[j];
                if (cur == '?') continue;
                if (expected == '?')
                {
                    expected = cur;
                    continue;
                }

                if (expected != cur)
                {
                    return false;
                }
            }
        }

        return true;
    }
}