using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCodeDay11;

internal class Day11 : BaseDay
{
    private string[] _input;

    public Day11()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        Instruction[] instructions = _input.Select(Instruction.Parse).ToArray();

        BigInteger acc = 2026;
        foreach (Instruction instruction in instructions)
        {
            acc = instruction.Apply(acc);
        }

        return new ValueTask<string>(acc.ToString());
    }
    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>("");
    }
}

public record Instruction(InstructionType Type, BigInteger Value, Predicate Predicate)
{
    public static Instruction Parse(string input)
    {
        string pattern = "acc = (.+) ([+-]) (.+) if (.+) ([><]) (.+)";
        string pattern2 = "acc = (.+) ([+-]) (.+)";
        var match = Regex.Match(input, pattern);
        if (!match.Success)
        {
            match = Regex.Match(input, pattern2);
        }

        InstructionType type = match.Groups[2].Value == "+" ? InstructionType.Addition : InstructionType.Subtraction;
        BigInteger value = type == InstructionType.Addition ? BigInteger.Parse(match.Groups[3].Value) : BigInteger.Parse(match.Groups[1].Value);

        Predicate predicate = null;
        if (match.Groups.Count > 4)
        {
            PredicateType predicateType = match.Groups[5].Value == ">" ? PredicateType.More : PredicateType.Less;
            predicate = new Predicate(predicateType, BigInteger.Parse(match.Groups[6].Value));
        }

        return new Instruction(type, value, predicate);
    }

    public BigInteger Apply(BigInteger input)
    {
        if (Predicate != null)
        {
            if (Predicate.Type == PredicateType.Less && input >= Predicate.Value)
            {
                return input;
            }
            if (Predicate.Type == PredicateType.More && input <= Predicate.Value)
            {
                return input;
            }
        }

        if (Type == InstructionType.Addition)
        {
            return input + Value;
        }
        else
        {
            return Value - input;
        }
    }
}

public enum InstructionType
{ 
    Addition,
    Subtraction
}

public record Predicate(PredicateType Type, BigInteger Value);

public enum PredicateType
{ 
    Less,
    More
}