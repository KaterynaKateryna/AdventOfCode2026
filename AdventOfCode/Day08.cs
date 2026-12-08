using System.Text;

namespace AdventOfCode;

internal class Day08 : BaseDay
{
    readonly string _seed;
    readonly int _start;
    readonly int _length;

    public Day08()
    {
        string[] lines = File.ReadAllLines(InputFilePath);
        _seed = lines[0].Split(":")[1].Trim();
        _start = int.Parse(lines[1].Split(":")[1].Trim());
        _length = int.Parse(lines[2].Split(":")[1].Trim());
    }

    public override ValueTask<string> Solve_1()
    {
        string str = _seed;

        int step = 1;
        while (str.Length < _start + _length)
        {
            var toAdd = new string(str.Substring(step - 1, step).Reverse().ToArray());
            str += toAdd;
            step++;
        }

        string pass = str.Substring(_start - 1, _length);

        return new ValueTask<string>(pass);
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>("");
    }
}
