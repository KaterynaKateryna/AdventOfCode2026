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
        int result = 0;
        for (int i = 0; i < _input.Length; ++i)
        {
            for (int j = 0; j < _input[i].Length; ++j)
            {
                if (_input[i][j] == '#') // optimization :)
                {
                    for (int k = 0; k < _input.Length - i; ++k)
                    {
                        for (int l = 1; l < _input[i].Length - j; ++l)
                        {
                            bool square = isSquare(i, j, k, l);
                            result += square ? 1 : 0;
                        }
                    }
                }
            }
        }

        return new ValueTask<string>(result.ToString());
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

    private bool isSquare(int i, int j, int xTransform, int yTransform)
    {
        if (_input[i][j] == '.')
        {
            return false;
        }
        if (i + xTransform >= _input.Length 
            || j + yTransform >= _input[i].Length 
            || _input[i + xTransform][j + yTransform] == '.'
        )
        {
            return false;
        }
        if (i + yTransform >= _input.Length
            || j - xTransform < 0
            || _input[i + yTransform][j - xTransform] == '.')
        {
            return false;
        }
        if (i + xTransform + yTransform >= _input.Length
            || j - xTransform + yTransform >= _input[i].Length
            || j - xTransform + yTransform < 0
            || _input[i + xTransform + yTransform][j - xTransform + yTransform] == '.')
        {
            return false;
        }

        return true;
    }
}
