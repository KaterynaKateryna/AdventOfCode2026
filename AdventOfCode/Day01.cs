namespace AdventOfCode;

public class Day01 : BaseDay
{
    private readonly List<int> _input;

    public Day01()
    {
        _input = File.ReadAllLines(InputFilePath).Select(x => int.Parse(x)).ToList();
    }

    public override ValueTask<string> Solve_1()
    {
        var res = _input
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .Aggregate(1, (x, y) => x * y.Key);
        return new (res.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var res = _input
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Take(3)
            .Aggregate(1, (x, y) => x * y.Key);
        return new(res.ToString());
    }
}
