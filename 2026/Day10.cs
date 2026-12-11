using System.Diagnostics;
using System.Xml;
using Point = (int x, int y);

namespace AdventOfCode._2026;

public class Day10 : AdventBase
{
    private readonly string input;
    private readonly List<Point> offsets = [(0, 1), (0, -1), (1, 0), (-1, 0)];

    public Day10() : base(2026, int.Parse(nameof(Day10)[3..]))
    {
        input = base.InputOneLine;
    }

    public override long PartOne()
    {
        List<(char[,] map, List<Point> starts)> maps = ParseInput();

        long result = 1;
        foreach (var map in maps)
        {
            result *= map.starts.Select(x => FewestInstructionsToShelter(map.map, x)).Sum();
        }

        return result;
    }
    
    public override long PartTwo()
    {
        List<(char[,] map, List<Point> starts)> maps = ParseInput();
        long r = FewestInstructionsAll(maps[0].map, maps[0].starts);
        return long.MinValue;
    }

    private int FewestInstructionsToShelter(char[,] map, Point start)
    {
        PriorityQueue<Point, int> pq = new();
        pq.Enqueue(start, 0);
        HashSet<Point> seen = [start];

        while (pq.TryDequeue(out Point cur, out int priority))
        {
            var nextPositions = GetNextPossiblePositions(map, cur);

            foreach (Point next in nextPositions)
            {
                if (seen.Add(next))
                {
                    pq.Enqueue(next, priority + 1);
                    if (map[next.y, next.x] == 'S')
                    {
                        return priority + 1;
                    }
                }
            }
        }

        throw new UnreachableException();
    }

    private List<Point> GetNextPossiblePositions(char[,] map, Point cur)
    {
        List<Point> nextPoints = [];
        
        foreach (Point offset in offsets)
        {
            Point next = (cur.x + offset.x, cur.y + offset.y);
            if (next.x < 0 || next.x >= map.GetLength(1) || next.y < 0 || next.y >= map.GetLength(0))
            {
                continue;
            }

            char n = map[next.y, next.x];
            if (n == '#')
            {
                continue;
            }
            nextPoints.Add(next);
        }

        return nextPoints;
    }

    private long FewestInstructionsAll(char[,] map, List<Point> starts)
    {
        Queue<(List<Point> positions, int prio)> queue = [];
        queue.Enqueue((starts, 0));

        while (queue.TryDequeue(out var positions))
        {
            foreach (Point delta in offsets)
            {
                List<Point> nextPositions = GetNextPositions(map, positions.positions, delta);
                if (nextPositions.All(x => map[x.y, x.x] == 'S'))
                {
                    return positions.prio;
                }
                queue.Enqueue((nextPositions, positions.prio + 1));
            }
        }
        
        return -1;
    }

    private List<Point> GetNextPositions(char[,] map, List<Point> positions, Point delta)
    {
        List<Point> validNextPositions = [];
        foreach (var pos in positions)
        {
            Point next = (pos.x + delta.x, pos.y + delta.y);
            if (next.x < 0 || next.x >= map.GetLength(1) || next.y < 0 || next.y >= map.GetLength(0))
            {
                continue;
            }

            char n = map[next.y, next.x];
            if (n == '#')
            {
                validNextPositions.Add(pos);
            }
            else
            {
                validNextPositions.Add(next);
            }
        }

        return validNextPositions;
    }

    private List<(char[,] map, List<Point> starts)> ParseInput()
    {
        List<(char[,] map, List<Point> tarts)> maps = [];
        var rawMaps = input.Split("\n\n");

        foreach (var rawMap in rawMaps)
        {
            List<Point> starts = [];
            var lines = rawMap.Split("\n");
            char[,] map = new char[lines.Length,lines[0].Length];
            
            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    map[y, x] = lines[y][x];
                    if (lines[y][x] == '@')
                    {
                        starts.Add((x, y));
                    }
                }
            }
            
            maps.Add((map, starts));
        }
        
        return maps;
    }
}