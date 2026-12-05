using System.Diagnostics;

namespace AdventOfCode._2026;

public class Day5 : AdventBase
{
    private readonly string input;

    public Day5() : base(2026, 5)
    {
        input = base.InputOneLine;
    }

    public override long PartOne()
    {
        List<IOperation> operations = ParseOperations(input);
        return FindAllNumbersPartOne(operations, 3, 0, []).Sum();
    }
    
    private HashSet<long> FindAllNumbersPartOne(List<IOperation> operations, int depth, long number, HashSet<long> aggregator)
    {
        if (depth == 0)
        {
            aggregator.Add(number);
            return aggregator;
        }
        
        foreach (var operation in operations)
        {
            FindAllNumbersPartOne(operations, depth - 1, operation.Execute(number), aggregator);
        }

        return aggregator;
    }

    public override long PartTwo()
    {
        List<IOperation> operations = ParseOperations(input);
        return FindAllNumbersPartTwo(operations).Sum();
    }
    
    private HashSet<long> FindAllNumbersPartTwo(List<IOperation> operations)
    {
        HashSet<long> reachable = [0];
        Queue<long> q = [];
        q.Enqueue(0);

        while (q.Count > 0)
        {
            long current = q.Dequeue();
            foreach (IOperation operation in operations)
            {
                long nextNumber = operation.Execute(current);
                if (nextNumber < 10_000 && nextNumber != current && reachable.Add(nextNumber))
                {
                    q.Enqueue(nextNumber);
                }
            }
        }
        
        return reachable;
    }
    
    private List<IOperation> ParseOperations(string line)
    {
        List<IOperation> operations = [];
        foreach (string o in line.Split(" "))
        {
            string operation = o.Replace("->", ",").Replace("[", "").Replace("]", "");
            IOperation op = operation[0] switch
            {
                '/' => new Divide(long.Parse(operation[1..])),
                '*' => new Multiply(long.Parse(operation[1..])),
                'o' => new Octal(),
                'b' => new Backspace(),
                _ => operation.Contains(",")
                    ? new Replace(long.Parse(operation.Split(",")[0]), long.Parse(operation.Split(",")[1]))
                    : new Append(long.Parse(operation)),
            };
            operations.Add(op);
        }

        return operations;
    }

    interface IOperation
    {
        long Execute(long number);
    }

    class Append(long operand) : IOperation
    {
        public long Execute(long number)
        {
            return number * 10 + operand;
        }
    }

    class Multiply(long operand) : IOperation
    {
        public long Execute(long number)
        {
            return number * operand;
        }
    }
    
    class Divide(long operand) : IOperation
    {
        public long Execute(long number)
        {
            return number / operand;
        }
    }
    
    class Replace(long operandA, long operandB) : IOperation
    {
        public long Execute(long number)
        {
            return long.Parse(number.ToString().Replace(operandA.ToString(), operandB.ToString()));
        }
    }

    class Octal : IOperation
    {
        public long Execute(long number)
        {
            return long.Parse(Convert.ToString(number, 8));
        }
    }

    class Backspace : IOperation
    {
        public long Execute(long number)
        {
            return number / 10;
        }
    }
}