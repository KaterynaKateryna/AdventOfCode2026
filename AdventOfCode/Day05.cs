namespace AdventOfCode;

internal class Day05 : BaseDay
{
    private readonly Operation[] _buttons;

    public Day05()
    {
        _buttons = File.ReadAllText(InputFilePath)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(Operation.Parse)
            .ToArray();
    }

    public override ValueTask<string> Solve_1()
    {
        HashSet<int> result = new HashSet<int>();
        for (int i = 0; i < _buttons.Length; i++)
        {
            for (int j = 0; j < _buttons.Length; ++j)
            {
                for (int k = 0; k < _buttons.Length; ++k)
                {
                    int res = 0;
                    res = _buttons[i].Press(res);
                    res = _buttons[j].Press(res);
                    res = _buttons[k].Press(res);
                    result.Add(res);
                }
            }
        }

        int sum = result.Sum();

        return new ValueTask<string>(sum.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        HashSet<int> visitedNumbers = new HashSet<int>();
        Queue<int> numbersToVisit = new Queue<int>();
        numbersToVisit.Enqueue(0);

        while (numbersToVisit.TryDequeue(out int toVisit))
        {
            foreach (Operation button in _buttons)
            {
                int newToVisit = button.Press(toVisit);
                if (newToVisit < 10000 && !visitedNumbers.Contains(newToVisit) && !numbersToVisit.Contains(newToVisit))
                {
                    numbersToVisit.Enqueue(newToVisit);
                }
            }
            visitedNumbers.Add(toVisit);
        }

        int result = visitedNumbers.Sum();

        return new ValueTask<string>(result.ToString());
    }

    
}

public class Operation(OperationType Type, int Value1, int Value2)
{
    public static Operation Parse(string input)
    {
        input = input.Replace("[", "").Replace("]", "");

        switch (input.Length)
        {
            case 1:
                return new Operation(OperationType.Apend, int.Parse(input), 0);
            case 2:
                return new Operation(input[0] == '*' ? OperationType.Multiply : OperationType.Divide, int.Parse(input[1].ToString()), 0);
            case 3:
                return new Operation(OperationType.Octal, 0, 0);
            case 4:
                return input == "bksp" ? new Operation(OperationType.Backspace, 0, 0)
                    : new Operation(OperationType.Replace, int.Parse(input[0].ToString()), int.Parse(input[3].ToString()));
            default:
                throw new NotSupportedException("Operation not supported.");
        }
    }

    public int Press(int input)
    {
        switch (Type)
        {
            case OperationType.Apend:
                return input != 0 ? int.Parse($"{input}{Value1}") : Value1;
            case OperationType.Multiply:
                return input * Value1;
            case OperationType.Divide:
                return input / Value1;
            case OperationType.Replace:
                return int.Parse(input.ToString().Replace(Value1.ToString(), Value2.ToString()));
            case OperationType.Backspace:
                return input < 10 ? 0 : int.Parse(input.ToString().Substring(0, input.ToString().Length - 1));
            case OperationType.Octal:
                return int.Parse(ToOctal(input));
            default:
                throw new NotSupportedException("Operation not supported.");
        }

    }

    private string ToOctal(int input)
    {
        string inputStr = input.ToString();

        int inputBy8 = input / 8;
        int bases = 0;
        while (inputBy8 > 0)
        {
            bases++;
            inputBy8 -= bases;
        }

        int remainder = input;
        string res = "";
        for (int i = bases; i >= 0; --i)
        {
            int pow = (int)Math.Pow(8, i);
            int nextDigit = remainder / pow;
            res += nextDigit.ToString();
            remainder = remainder % pow;
        }

        return res;
    }
}

public enum OperationType
{
    Apend,
    Multiply,
    Divide,
    Replace,
    Octal,
    Backspace
}
