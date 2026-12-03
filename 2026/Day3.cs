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
                if (input[y][x] != '#')
                {
                    continue;
                }
                
                // Hier jetzt jede Square größe Untersuchen
                for (int size = 1; size < maxX; size++)
                {
                    if (IsSquare(input, (x, y), size, 0, out Square? square))
                    {
                        foundSquares.Add(square!);
                    }
                }
            }
        }
        
        return foundSquares.Count;
    }

    public override long PartTwo()
    {
        HashSet<Square> foundSquares = [];
        
        for (int y = 0; y < input.Count; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] != '#')
                {
                    continue;
                } 
                
                // Length of square
                for (int size = 1; size < maxX; size++) // TODO Optimize max - remaining size
                {
                    for (int tilt = -size; tilt <= size; tilt++)
                    {
                        if (IsSquare(input, (x, y), size, tilt, out Square? square) && square!.AllDistinct())
                        {
                            foundSquares.Add(square);
                        }
                    }
                }
            }
        }
        
        return foundSquares.Count;
    }

    private bool IsSquare(List<string> map, Point curPos, int size, int tilt, out Square? result)
    {
        result = null;
        Point p1;
        Point p2;
        Point p3;
        Point p4;
        if (tilt == 0)
        {
            p1 = curPos;
            p2 = (curPos.x, curPos.y + size);
            p3 = (curPos.x + size, curPos.y + size);
            p4 = (curPos.x + size, curPos.y);
        }
        else
        {
            p1 = curPos;
            p2 = (curPos.x + tilt, curPos.y + size - 1);
            p3 = (curPos.x + size + tilt - 1, curPos.y + size + (tilt * -1) - 1);
            p4 = (curPos.x + size - 1, curPos.y + (tilt * -1));
        }

        Span<Point> col = stackalloc Point[4];
        col[0] = p1;
        col[1] = p2;
        col[2] = p3;
        col[3] = p4;
        if (col.Any(x => x.x >= maxX || x.x < 0 || x.y >= maxY || x.y < 0))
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

    record Square(Point P1, Point P2, Point P3, Point P4)
    {
        private readonly HashSet<Point> points = [P1, P2, P3, P4];

        public bool AllDistinct() => points.Distinct().Count() == 4;
        
        public virtual bool Equals(Square? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return other!.points.SetEquals(points);
        }

        public override int GetHashCode()
        {
            int hash = 0;
            foreach (Point p in points)
            {
                hash ^= p.GetHashCode();
            }

            return hash;
        }
    }
}

static class SpanExtension
{
    extension(Span<Point> collection)
    {
        public bool Any(Func<Point, bool> func)
        {
            foreach (Point p in collection)
            {
                if (func(p))
                {
                    return true;
                }
            }

            return false;
        }

        public bool All(Func<Point, bool> func)
        {
            foreach (Point p in collection)
            {
                if (!func(p))
                {
                    return false;
                }
            }

            return true;
        }
    }
}