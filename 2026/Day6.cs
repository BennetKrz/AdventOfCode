using System.Diagnostics;
using System.Text;

using Offset = (long x1, long y1, long x2, long y2, long[,] grid);

namespace AdventOfCode._2026;

public class Day6 : AdventBase
{
    private readonly List<string> input;

    public Day6() : base(2026, int.Parse(nameof(Day6)[3..]))
    {
        input = base.Input.ToList();
    }

    public override long PartOne()
    {
        var graph = ParseInput();
        var corners = graph.Where(x => x.Value.Count == 2).Select(x => x.Key);
        var result = corners.Select(x => (x, GetDistancesToAllFrom(graph, x)));

        var set = result.Select(x => x.Item2.ToHashSet());
        return set.Aggregate((a, b) =>
        {
            a.IntersectWith(b);
            return a;
        }).First().key;
    }

    public override long PartTwo()
    {
        var graph = ParseInput();
        var paths = GetCornerPaths(graph);

        long[,] grid = BuildGrid(graph, paths);
        List<long[,]> grids = BuildsPermutations(grid);

        Offset targetOffsets = GetTargetOffsets();
        List<Offset> offsets = GetAllOffsets(grids);

        var r = offsets.First(x => x.x1 == targetOffsets.x1 && x.y1 == targetOffsets.y1 && x.x2 == targetOffsets.x2 && x.y2 == targetOffsets.y2);

        long offsetX = -1;
        long offsetY = -1;
        long resultX = -1;
        long resultY = -1;
        for (int x = 0; x < r.grid.GetLength(1); x++)
        {
            for (int y = 0; y < r.grid.GetLength(0); y++)
            {
                if (grid[y, x] == 1)
                {
                    offsetX = x - 47;
                    offsetY = y - 30;
                }
                if (grid[y, x] == 2026)
                {
                    resultX = x;
                    resultY = y;
                }
            }
        }

        resultX -= offsetX;
        resultY -= offsetY;
        Console.WriteLine($"Solution X: {resultX} | Y: {resultY}");
        
        
        return base.PartTwo();
    }

    private List<Offset> GetAllOffsets(List<long[,]> grids)
    {
        List<Offset> offsets = [];
        
        foreach (var grid in grids)
        {
            long posX1 = 0;
            long posY1 = 0;
            long posX2 = 0;
            long posY2 = 0;
            long posX3 = 0;
            long posY3 = 0;
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    long cur = grid[y, x];
                    if (cur == 1)
                    {
                        posX1 = x;
                        posY1 = y;
                    } else if (cur == 2)
                    {
                        posX2 = x;
                        posY2 = y;
                    } else if (cur == 3)
                    {
                        posX3 = x;
                        posY3 = y;
                    }
                }
            }
            
            offsets.Add((posX1 - posX2, posY1 - posY2, posX2 - posX3, posY2 - posY3, grid));
        }

        return offsets;
    }

    private Offset GetTargetOffsets()
    {
        return (47 - 29, 30 - 59, 29 - 56, 59 - 35, null);
    }

    private List<long[,]> BuildsPermutations(long[,] grid)
    {
        List<long[,]> grids = [grid];
        long[,] flipped = FlipVertical(grid);
        grids.Add(flipped);
        
        for (int i = 0; i < 3; i++)
        {
            grid = RotateClockwise(grid);
            flipped = RotateClockwise(flipped);
            grids.Add(grid);
            grids.Add(flipped);
        }
        
        return grids;
    }

    private long[,] BuildGrid(Dictionary<long, List<long>> graph, List<(long start, long end, List<long> path)> paths)
    {
        var length = (long)Math.Sqrt(graph.SelectMany(x => x.Value).Distinct().Count());
        long[,] grid = new long[length, length];

        long start = paths[0].start;
        var startPaths = paths.Where(x => x.start == start).ToList();

        for (int x = 0; x < length; x++)
        {
            long target = startPaths[0].path[x];
            grid[0, x] = target;
            graph.Remove(target);
        }
        
        for (int y = 0; y < length; y++)
        {
            long target = startPaths[1].path[y];
            grid[y, 0] = target;
            graph.Remove(target);
        }
        
        for (int x = 1; x < length; x++)
        {
            for (int y = 1; y < length; y++)
            {
                long cur = grid[y, x];
                if (cur == 0)
                {
                    long neighborX = grid[y, x - 1];
                    long neighborY = grid[y - 1, x];
                    long target = FindAdjacent(graph, neighborX, neighborY);
                    graph.Remove(target);
                    grid[y, x] = target;
                }
            }
        }
        
        return grid;
    }

    private long FindAdjacent(Dictionary<long, List<long>> graph, long neighborX, long neighborY)
    {
        foreach (var key in graph)
        {
            if (key.Value.Contains(neighborX) && key.Value.Contains(neighborY))
            {
                return key.Key;
            }
        }

        throw new UnreachableException();
    }

    private List<(long start, long end, List<long> path)> GetCornerPaths(Dictionary<long, List<long>> graph)
    {
        var corners = graph.Where(x => x.Value.Count == 2).ToList();
        var lenght = Math.Sqrt(graph.Select(x => x.Value).SelectMany(x => x).Distinct().Count());

        var paths = new List<(long start, long end, List<long> path)>();
        foreach (var c1 in corners)
        {
            foreach (var c2 in corners)
            {
                if (c1.Key != c2.Key && (!paths.Any(x => x.start == c1.Key && x.end == c2.Key) && !paths.Any(x => x.start == c2.Key && x.end == c1.Key)))
                {
                    var path = GetPath(graph, c1.Key, c2.Key);
                    paths.Add((c1.Key, c2.Key, path));
                }
            }
        }

        return paths.Where(x => x.path.Count == lenght).ToList();
    }

    private long[,] RotateClockwise(long[,] array)
    {
        long[,] newArray = new long[array.GetLength(0), array.GetLength(1)];
        for (int i = array.GetLength(0) - 1; i >= 0; --i)
        {
            for (int j = 0; j < array.GetLength(1); ++j)
            {
                newArray[j, array.GetLength(1) - 1 - i] = array[i,j];
            }
        }

        return newArray;
    }

    private long[,] FlipVertical(long[,] array)
    {
        long[,] newArray = new long[array.GetLength(0), array.GetLength(1)];
        for (int x = 0; x < array.GetLength(0); x++)
        {
            for (int y = array.GetLength(1) - 1; y >= 0; y--)
            {
                newArray[x, array.GetLength(1) - 1 - y] = array[x, y];
            }
        }

        return newArray;
    }

    private List<long> GetPath(Dictionary<long, List<long>> graph, long start, long target)
    {
        PriorityQueue<(long node, List<long> path), int> queue = new();
        HashSet<long> seen = [start];
        queue.Enqueue((start, [start]), 0);

        while (queue.TryDequeue(out (long node, List<long> path) tuple, out int priority))
        {
            List<long> reachable = graph[tuple.node].Where(x => !seen.Contains(x)).ToList();
            foreach (long l in reachable)
            {
                var newPath = new List<long>(tuple.path) { l };

                queue.Enqueue((l, newPath), priority + 1);
                seen.Add(l);
                if (l == target)
                {
                    return newPath;
                }
            }
        }

        throw new UnreachableException();
    }

    private List<(long key, long distance)> GetDistancesToAllFrom(Dictionary<long, List<long>> graph, long start)
    {
        List<(long key, long distance)> result = [(start, 0)];

        PriorityQueue<long, long> queue = new();
        queue.Enqueue(start, 0);
        HashSet<long> seen = [start];

        while (queue.TryDequeue(out long cur, out long priority))
        {
            List<long> reachable = graph[cur].Where(x => !seen.Contains(x)).ToList();
            foreach (long l in reachable)
            {
                queue.Enqueue(l, priority + 1);
                result.Add((l, priority + 1));
                seen.Add(l);
            }
        }
        
        return result;
    } 

    private Dictionary<long, List<long>> ParseInput()
    {
        Dictionary<long, HashSet<long>> graph = [];
        foreach (string s in input)
        {
            long key = long.Parse(s.Split("-")[0]);
            List<long> values = s.Split("-")[1].Split(",").Select(long.Parse).ToList();
            
            if (!graph.ContainsKey(key))
            {
                graph.Add(key, []);
            }
            
            foreach (long l in values)
            {
                graph[key].Add(l);
                if (!graph.ContainsKey(l))
                {
                    graph.Add(l, []);
                }
                graph[l].Add(key);
            }
        }

        return graph.ToDictionary(x => x.Key, x => x.Value.ToList());
    }
    
    static void Print(long[,] array)
    {
        StringBuilder sb = new();
        for (int x = 0; x < array.GetLength(0); x++)
        {
            for (int y = 0; y < array.GetLength(1); y++)
            {
                sb.Append(array[x, y].ToString().PadLeft(5));
            }

            sb.Append("\n");
        }

        Console.WriteLine(sb.ToString());
    }
}