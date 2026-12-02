using System.Runtime.CompilerServices;

namespace AdventOfCode;

public abstract class AdventBase(int year, int day) : IAdventDay
{
    private static readonly string ProjectRoot = GetProjectRoot();

    private static string GetProjectRoot([CallerFilePath] string sourceFile = "")
        => Path.GetDirectoryName(sourceFile)!;

    private readonly string path = Path.Combine(ProjectRoot, year.ToString(), "Input", $"day_{day}.txt");

    protected string InputOneLine
    {
        get
        {
            CheckFile();
            return File.ReadAllText(path);
        }
    }

    protected string[] Input
    {
        get
        {
            CheckFile();
            return File.ReadAllLines(path);
        }
    }

    protected T[] GetConvertedInput<T>()
    {
        return Input.Select(x => (T)x.Cast<T>()).ToArray();
    }

    public virtual long PartOne()
    {
        return long.MinValue;
    }

    public virtual long PartTwo()
    {
        return long.MinValue;
    }

    private void CheckFile()
    {
        if (!File.Exists(path))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, GetInput());
        }
    }
    
    private string GetInput()
    {
        HttpClient client = new()
        {
            BaseAddress = new Uri("https://adventofcode.com"),
        };
        client.DefaultRequestHeaders.Add("cookie", GetSessionSecret());

        Task<string> content = client.GetStringAsync($"/{year}/day/{day}/input");
        content.Wait();
        return content.Result;
    }

    private string GetSessionSecret()
    {
        string sessionSecretFilePath = Path.Combine(ProjectRoot, "session.secret");
        return File.Exists(sessionSecretFilePath) ? File.ReadAllText(sessionSecretFilePath) : "session=11111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
    }
}