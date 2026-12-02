namespace AdventOfCode._2015;

public class Day7 : AdventBase
{
    private readonly List<string> input;
    
    public Day7() : base(2015, 7)
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        
        return 0;
    }

    class Wire(IGate input)
    {
        public IGate input = input;
        
        public int GetOutput()
        {
            return 0;
        }
    }

    interface IGate
    {
        int Output();
    }

    class ConstantInput(int value) : IGate
    {
        public int Output()
        {
            return value;
        }
    }
}