using System.Text;

namespace AdventOfCode;

internal class Day08 : BaseDay
{
    readonly string _seed;
    readonly long _start;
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
        return Solve(_start);
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>("WIP");
        return Solve(_start + 100000000000000);
    }

    private ValueTask<string> Solve(long start)
    {
        long arrayLength = start + _length;
        char[] str = new char[arrayLength];

        Array.Copy(_seed.ToCharArray(), str, _seed.Length);

        int step = 1;
        int pointer = _seed.Length;
        while (pointer < str.Length)
        {
            for (int i = step + step - 2; i >= step - 1 && pointer < str.Length; --i)
            {
                str[pointer] = str[i];
                ++pointer;
            }
            step++;
        }

        char[] pass = new char[_length];
        Array.Copy(str, start - 1, pass, 0, _length);

        return new ValueTask<string>(new string(pass));
    }
}
