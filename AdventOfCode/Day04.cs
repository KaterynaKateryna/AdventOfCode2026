using System.Text.RegularExpressions;

namespace AdventOfCode;

internal class Day04 : BaseDay
{
    private readonly string[] _input;

    private readonly char[] _colors = ['r', 'o', 'y', 'g', 'b', 'v'];

    public Day04()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        int result = _input.Select(x => GetInstructions(x)).Sum();
        return new ValueTask<string>(result.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        string barcode = _input.Aggregate("", (x, y) => x + y);
        int result = GetInstructions(barcode);
        return new ValueTask<string>(result.ToString());
    }

    private int GetInstructions(string barcode)
    {
        for (int l = 1; l < barcode.Length; ++l)
        {
            char[] pattern = new string('?', l).ToCharArray();
            bool isValidPattern = true;
            for (int i = 0; i < barcode.Length; i += l)
            {
                var segment = barcode.Skip(i).Take(l).ToArray();
                for (int j = 0; j < segment.Length; ++j)
                {
                    if (pattern[j] == '?')
                    {
                        pattern[j] = segment[j];
                    }
                    else if (pattern[j] != segment[j] && segment[j] != '?')
                    {
                        isValidPattern = false;
                        break;
                    }
                }
                if (!isValidPattern)
                {
                    break;
                }
            }
            if (isValidPattern)
            {
                if (IsValidPattern(barcode, pattern))
                {
                    return pattern.Length;
                }
            }
        }

        return barcode.Length;
    }

    private bool IsValidPattern(string barcode, char[] pattern)
    {
        if (!pattern.Any(x => x == '?'))
        {
            return IsMatch(barcode, pattern);
        }

        foreach (var color in _colors)
        {
            int questionPosition = pattern.IndexOf('?');
            pattern[questionPosition] = color;
            if (IsValidPattern(barcode, pattern))
            {
                return true;
            }
            else
            {
                pattern[questionPosition] = '?';
            }
        }
        return false;
    }

    private bool IsMatch(string barcode, char[] pattern)
    {
        for (int i = 0; i < barcode.Length; i += pattern.Length)
        {
            var segment = barcode.Skip(i).Take(pattern.Length).ToArray();
            for (int j = 0; j < segment.Length; ++j)
            {
                if (pattern[j] != segment[j] && segment[j] != '?')
                {
                    return false;
                }
            }
        }

        return true;
    }
}
