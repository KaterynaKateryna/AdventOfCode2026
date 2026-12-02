using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode;

internal class Day02 : BaseDay
{
    private readonly Dictionary<char, int> _map = new Dictionary<char, int>()
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 }
    };

    private readonly string _input;

    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        int distance = 0;
        int position = 0;
        foreach (char step in _input)
        {
            int destination = _map[step];
            if (destination <= position)
            {
                distance += _map.Keys.Count - position + destination;
            }
            else
            {
                distance += destination - position;
            }

            position = destination;
        }

        return new ValueTask<string>(distance.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>("");
    }
}
