using System.Text.RegularExpressions;

namespace AdventOfCode;

internal class Day07 : BaseDay
{
    private readonly string[] _input;

    public Day07()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        var dictionary = _input.Select(Direction.Parse).GroupBy(x => x.Location).ToDictionary(x => x.Key, y => y.ToList());
        Direction shovel = dictionary["SHOVEL"].First();

        Coordinates result = GetCoordinates(new List<Direction> { shovel }, dictionary);

        return new ValueTask<string>($"{result.X},{result.Y}");
    }

    public override ValueTask<string> Solve_2()
    {
        var dictionary = _input.Select(Direction.Parse).GroupBy(x => x.Location).ToDictionary(x => x.Key, y => y.ToList());
        Direction x = dictionary["X"].First();

        Coordinates result = GetCoordinates(new List<Direction> { x }, dictionary);

        return new ValueTask<string>($"{result.X},{result.Y}");
    }

    private Coordinates GetCoordinates(List<Direction> nodeDirections, Dictionary<string, List<Direction>> nodes)
    {
        foreach (Direction node in nodeDirections)
        {
            if (node.Position != null || node.Type == DirectionType.Coordinates)
            {
                return node.Position;
            }

            if (node.Type == DirectionType.Offset)
            {
                if (!nodes.ContainsKey(node.From))
                {
                    continue;
                }
                Coordinates position = GetCoordinates(nodes[node.From], nodes);
                node.Position = new Coordinates(position.X + node.X, position.Y + node.Y);
                return node.Position;
            }

            if (node.Type == DirectionType.Between)
            {
                if (!nodes.ContainsKey(node.From))
                {
                    continue;
                }
                if (!nodes.ContainsKey(node.To))
                {
                    continue;
                }

                Coordinates positionFrom = GetCoordinates(nodes[node.From], nodes);
                Coordinates positionTo = GetCoordinates(nodes[node.To], nodes);

                int newX = positionFrom.X > positionTo.X ? positionTo.X + (positionFrom.X - positionTo.X) / 2
                    : positionFrom.X + (positionTo.X - positionFrom.X) / 2;
                int newY = positionFrom.Y > positionTo.Y ? positionTo.Y + (positionFrom.Y - positionTo.Y) / 2
                    : positionFrom.Y + (positionTo.Y - positionFrom.Y) / 2;

                node.Position = new Coordinates(newX, newY);
                return node.Position;
            }
        }

        throw new InvalidOperationException("coordinates not found");
    }
}

public record Direction(
    string Location, 
    DirectionType Type, 
    int X, 
    int Y, 
    string From, 
    string To,
    Coordinates Position
)
{
    public Coordinates Position { get; set; } = Position;

    public static Direction Parse(string input)
    {
        string patternCoordinates = "(.+) is at (.+),(.+)";
        string patternOffset = "(.+) is (.+),(.+) from (.+)";
        string patternBetween = "(.+) is between (.+) and (.+)";

        Match matchCoordinates = Regex.Match(input, patternCoordinates);
        if (matchCoordinates.Success)
        {
            return new Direction(
                matchCoordinates.Groups[1].Value,
                DirectionType.Coordinates,
                int.Parse(matchCoordinates.Groups[2].Value),
                int.Parse(matchCoordinates.Groups[3].Value),
                null,
                null, 
                new Coordinates(int.Parse(matchCoordinates.Groups[2].Value), int.Parse(matchCoordinates.Groups[3].Value))
            );
        }

        Match matchOffset = Regex.Match(input, patternOffset);
        if (matchOffset.Success)
        {
            return new Direction(
                matchOffset.Groups[1].Value,
                DirectionType.Offset,
                int.Parse(matchOffset.Groups[2].Value),
                int.Parse(matchOffset.Groups[3].Value),
                matchOffset.Groups[4].Value,
                null,
                null
            );
        }

        Match matchBetween = Regex.Match(input, patternBetween);
        if (matchBetween.Success)
        {
            return new Direction(
                matchBetween.Groups[1].Value,
                DirectionType.Between,
                0,
                0,
                matchBetween.Groups[2].Value,
                matchBetween.Groups[3].Value,
                null
            );
        }

        throw new ArgumentException("can't parse direction");
    }
}

public record Coordinates(int X, int Y);

public enum DirectionType
{ 
    Coordinates,
    Offset,
    Between
}
