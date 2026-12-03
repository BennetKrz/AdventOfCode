using Microsoft.Extensions.FileProviders;

namespace AdventOfCode._2026;

using Point = (int x, int y);

public class Day3 : AdventBase
{
    private readonly List<string> input;
    private readonly int maxX;
    private readonly int maxY;

    public Day3() : base(2026, 3)
    {
        input = base.Input.ToList();
        maxX = input[0].Length;
        maxY = input.Count;
    }

    public override long PartOne()
    {
        HashSet<Square> foundSquares = [];
        
        for (int y = 0; y < input.Count; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                // Hier jetzt jede Square größe Untersuchen
                for (int s = 1; s < maxX; s++)
                {
                    if (IsSquare(input, (x, y), s, out Square? square))
                    {
                        Console.WriteLine($"Wanting to add {square!}");
                        bool r = foundSquares.Add(square!);
                        Console.WriteLine($"Added: {r}");
                    }
                    
                }
            }
        }
        
        return foundSquares.Count;
    }

    public override long PartTwo()
    {
        return base.PartTwo();
    }

    private bool IsSquare(List<string> map, Point curPos, int size, out Square? result)
    {
        result = null;
        Point p1 = curPos;
        Point p2 = (curPos.x, curPos.y + size);
        Point p3 = (curPos.x + size, curPos.y + size);
        Point p4 = (curPos.x + size, curPos.y);

        HashSet<Point> col = [p1, p2, p3, p4];
        if (col.Any(x => x.x >= maxX || x.y >= maxY))
        {
            return false;
        }
        
        if (col.All(x => map[x.y][x.x] == '#'))
        {
            result = new(p1, p2, p3, p4);
            return true;
        }
        
        return false;
    }

    record Square(Point p1, Point p2, Point p3, Point p4)
    {
        private readonly HashSet<Point> points = [p1, p2, p3, p4];
        
        public virtual bool Equals(Square? other)
        {
            return other!.points.SetEquals(points);
        }

        public override int GetHashCode()
        {
            return points.GetHashCode();
        }
    }
}