using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode;

internal class Day03 : BaseDay
{
    private readonly char[][] _input;

    public Day03()
    {
        _input = File.ReadAllLines(InputFilePath).Select(x => x.ToCharArray()).ToArray();
    }

    public override ValueTask<string> Solve_1()
    {
        int result = 0;
        for (int i = 0; i < _input.Length; ++i)
        {
            for (int j = 0; j < _input[i].Length; ++j)
            {
                for (int k = 1; k < _input[i].Length - j; ++k)
                {
                    bool square = isSquare(i, j, k);
                    result += square ? 1 : 0;
                }
            }
        }

        return new ValueTask<string>(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>("");
    }

    private bool isSquare(int i, int j, int size)
    {
        if (_input[i][j] == '.')
        {
            return false;
        }
        if (i + size >= _input.Length || _input[i + size][j] == '.')
        {
            return false;
        }
        if (j + size >= _input[i].Length || _input[i][j + size] == '.')
        {
            return false;
        }
        if (_input[i + size][j + size] == '.')
        {
            return false;
        }

        return true;
    }
}
