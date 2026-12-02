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
            distance += getDistance(destination, position);
            position = destination;
        }

        return new ValueTask<string>(distance.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        Dictionary<int, int> instructions = _input
            .GroupBy(x => x)
            .ToDictionary(g => _map[g.Key], g => g.Count());

        Dictionary<int, List<int>> distances = new Dictionary<int, List<int>>();
        for (int i = 0; i < _map.Keys.Count; ++i)
        {
            distances[i] = new List<int>();
            for (int j = i; j >= 0; --j)
            {
                distances[i].Add(j);
            }
            for (int j = _map.Keys.Count-1; j > i; --j)
            {
                distances[i].Add(j);
            }
        }

        int distance = 0;
        int position = 0;

        for (int i = 0; i < _input.Length; ++i)
        {
            foreach (int d in distances[position])
            {
                if (instructions.ContainsKey(d) && instructions[d] > 0)
                {
                    distance += getDistance(d, position);
                    position = d;
                    instructions[d] -= 1;
                    break;
                }
            }
        }

        return new ValueTask<string>(distance.ToString());
    }

    private int getDistance(int destination, int position)
    { 
        if (destination <= position)
        {
            return _map.Keys.Count - position + destination;
        }
        else
        {
            return destination - position;
        }
    }
}
