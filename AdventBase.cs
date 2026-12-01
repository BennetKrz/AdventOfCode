using System.Runtime.InteropServices;

namespace AdventOfCode;

public abstract class AdventBase(int year, int day) : IAdventDay
{
    private readonly string path = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? @$"..\..\..\{year}\Input\day_{day}.txt" 
        : $"../../../{year}/Input/day_{day}.txt";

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
        string sessionSecretFilePath = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? @"..\..\..\session.secret"
            : "../../../session.secret";
        return File.Exists(sessionSecretFilePath) ? File.ReadAllText(sessionSecretFilePath) : "session=11111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
    }
}