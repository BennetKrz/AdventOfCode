using System.Collections.Frozen;
using System.Diagnostics;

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

        paths = paths.Where(x => x.path.Count == lenght).ToList();
        
        var p1 = GetPath(graph, corners[0].Key, corners[1].Key);
        var p2 = GetPath(graph, corners[1].Key, corners[2].Key);
        
        return base.PartTwo();
    }

    private List<long> GetPath(Dictionary<long, List<long>> graph, long start, long target)
    {
        PriorityQueue<(long node, List<long> path), int> queue = new();
        HashSet<long> seen = [start];
        queue.Enqueue((start, [0]), 0);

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
}