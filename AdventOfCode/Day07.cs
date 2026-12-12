using AdventOfCodeDay10;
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
        var dictionary = _input.Select(Direction.Parse).GroupBy(x => x.Location)
            .ToDictionary(x => x.Key, y => new Node(y.First().Location, null, y.ToList()));
        Node shovel = dictionary["SHOVEL"];

        Coordinates result = GetCoordinates(shovel, dictionary, new Stack<string>());

        //Direction[] directions = _input.Select(Direction.Parse).ToArray();
        //Coordinates result = Visit(directions, "SHOVEL");

        return new ValueTask<string>(result == null ? "not found" : $"{result.X},{result.Y}");
    }

    public override ValueTask<string> Solve_2()
    {
        /*var dictionary = _input.Select(Direction.Parse).GroupBy(x => x.Location)
            .ToDictionary(x => x.Key, y => new Node(y.First().Location, null, y.ToList()));

        var offsets = dictionary.Values.SelectMany(x => x.Directions.Where(y => y.Type == DirectionType.Offset)).ToList();
        foreach (var offset in offsets)
        {
            var mirrorOffset = new Direction(
                $"{offset.From} is {-offset.X},{-offset.Y} from {offset.Location}",
                offset.From,
                DirectionType.Offset,
                -offset.X,
                -offset.Y,
                offset.Location,
                null
            );

            if (!dictionary.ContainsKey(mirrorOffset.Location))
            {
                dictionary[mirrorOffset.Location] = new Node(mirrorOffset.Location, null, new List<Direction> { mirrorOffset });
            }
            else
            {
                dictionary[mirrorOffset.Location].Directions.Add(mirrorOffset);
            }
        }

        var betweens = dictionary.Values.SelectMany(x => x.Directions.Where(y => y.Type == DirectionType.Between)).ToList();
        foreach (var between in betweens)
        {

            var nextInLineA = new Direction(
                $"{between.From} is next in Line after {between.To} and {between.Location}",
                between.From,
                DirectionType.NextInLine,
                0,
                0,
                between.To,
                between.Location
            );

            if (!dictionary.ContainsKey(nextInLineA.Location))
            {
                dictionary[nextInLineA.Location] = new Node(nextInLineA.Location, null, new List<Direction> { nextInLineA });
            }
            else
            {
                dictionary[nextInLineA.Location].Directions.Add(nextInLineA);
            }

            var nextInLineB = new Direction(
                $"{between.To} is next in Line after {between.From} and {between.Location}",
                between.To,
                DirectionType.NextInLine,
                0,
                0,
                between.From,
                between.Location
            );

            if (!dictionary.ContainsKey(nextInLineB.Location))
            {
                dictionary[nextInLineB.Location] = new Node(nextInLineB.Location, null, new List<Direction> { nextInLineB }); ;
            }
            else
            {
                dictionary[nextInLineB.Location].Directions.Add(nextInLineB);
            }
        }


        Node x = dictionary["X"];

        var visited = new Stack<string>();
        Coordinates result = GetCoordinates(x, dictionary, visited);
        */

        var directions = _input.Select(Direction.Parse).ToList();
        Coordinates result = Visit(directions, "X");

        return new ValueTask<string>(result == null ? "not found" : $"{result.X},{result.Y}");
    }

    private Coordinates Visit(List<Direction> directions, string target)
    {
        Dictionary<string, Coordinates> positions = new Dictionary<string, Coordinates>();

        var coordinates = directions.Where(d => d.Type == DirectionType.Coordinates);
        foreach (var coordinate in coordinates)
        {
            positions[coordinate.Location] = new Coordinates(coordinate.X, coordinate.Y);
        }

        var betweens = directions.Where(d => d.Type == DirectionType.Between).ToList();
        foreach (var a in betweens)
        {
            foreach (var b in betweens)
            {
                if (a.Location == b.Location && a.To == b.To && a.From != b.From)
                {
                    //Console.WriteLine($"{a.From}={b.From}");
                    var offset = new Direction(
                        $"{a.From} is 0,0 from {b.From}",
                        a.From,
                        DirectionType.Offset,
                        0,
                        0,
                        b.From,
                        null
                    );
                    directions.Add(offset); 
                }
                if (a.Location == b.Location && a.From == b.From && a.To != b.To)
                {
                    //Console.WriteLine($"{a.To}={b.To}");
                    var offset = new Direction(
                        $"{a.To} is 0,0 from {b.To}",
                        a.To,
                        DirectionType.Offset,
                        0,
                        0,
                        b.To,
                        null
                    );
                    directions.Add(offset);
                }

                if (a.To == b.To && a.From == b.From && a.Location != b.Location)
                {
                    //Console.WriteLine($"{a.Location}={b.Location}");
                    var offset = new Direction(
                        $"{a.Location} is 0,0 from {b.Location}",
                        a.Location,
                        DirectionType.Offset,
                        0,
                        0,
                        b.Location,
                        null
                    );
                    directions.Add(offset);
                }
            }
        }

        bool changeMade = false;
        do
        {
            changeMade = false;
            var offsets = directions.Where(d => d.Type == DirectionType.Offset).ToList();
            foreach (var offset in offsets)
            {
                if (positions.ContainsKey(offset.From) && !positions.ContainsKey(offset.Location))
                {
                    var fromPosition = positions[offset.From];
                    positions[offset.Location] = new Coordinates(fromPosition.X + offset.X, fromPosition.Y + offset.Y);
                    changeMade = true;
                }
                if (positions.ContainsKey(offset.Location) && !positions.ContainsKey(offset.From))
                {
                    var locationPosition = positions[offset.Location];
                    positions[offset.From] = new Coordinates(locationPosition.X - offset.X, locationPosition.Y - offset.Y);
                    changeMade = true;
                }
            }
            foreach (var between in betweens)
            {
                if (positions.ContainsKey(between.From) && positions.ContainsKey(between.To) && !positions.ContainsKey(between.Location))
                {
                    var positionFrom = positions[between.From];
                    var positionTo = positions[between.To];

                    int newX = positionFrom.X > positionTo.X ? positionTo.X + (positionFrom.X - positionTo.X) / 2
                        : positionFrom.X + (positionTo.X - positionFrom.X) / 2;
                    int newY = positionFrom.Y > positionTo.Y ? positionTo.Y + (positionFrom.Y - positionTo.Y) / 2
                        : positionFrom.Y + (positionTo.Y - positionFrom.Y) / 2;
                    positions[between.Location] = new Coordinates(newX, newY);
                    changeMade = true;
                }
                if (positions.ContainsKey(between.From) && positions.ContainsKey(between.Location) && !positions.ContainsKey(between.To))
                {
                    var positionFrom = positions[between.From];
                    var positionLocation = positions[between.Location];

                    positions[between.To] = new Coordinates(positionFrom.X + 2 * positionLocation.X, positionFrom.Y + 2 * positionLocation.Y);
                    changeMade = true;
                }
                if (positions.ContainsKey(between.To) && positions.ContainsKey(between.Location) && !positions.ContainsKey(between.From))
                {
                    var positionTo = positions[between.To];
                    var positionLocation = positions[between.Location];

                    positions[between.From] = new Coordinates(positionTo.X + 2 * positionLocation.X, positionTo.Y + 2 * positionLocation.Y);
                    changeMade = true;
                }
                /*if (offsets.Any(x => x.Location == between.To && (x.From == between.Location || x.From == between.From))
                        || offsets.Any(x => x.From == between.To && (x.Location == between.Location || x.Location == between.From)))
                {
                    Console.WriteLine("smth");
                }
                if (offsets.Any(x => x.Location == between.Location && (x.From == between.To || x.From == between.From))
                        || offsets.Any(x => x.From == between.Location && (x.Location == between.To || x.Location == between.From)))
                {
                    Console.WriteLine("smth");
                }
                if (offsets.Any(x => x.Location == between.From && (x.From == between.To || x.From == between.Location))
                        || offsets.Any(x => x.From == between.From && (x.Location == between.To || x.Location == between.Location)))
                {
                    Console.WriteLine("smth");
                }*/
            }
        }
        while (changeMade);

        if (positions.ContainsKey(target))
        {
            return positions[target];
        }
        return null;
    }

    private Coordinates GetCoordinates(Node node, Dictionary<string, Node> nodes, Stack<string> visited)
    {
        if (node.Position != null)
        {
            return node.Position;
        }

        foreach (Direction dir in node.Directions)
        {
            if (visited.Contains(dir.RawInput))
            {
                continue;
            }

            visited.Push(dir.RawInput);

            if (dir.Type == DirectionType.Coordinates)
            {
                node.Position = new Coordinates(dir.X, dir.Y);
                return node.Position;
            }

            if (dir.Type == DirectionType.Offset)
            {
                if (!nodes.ContainsKey(dir.From))
                {
                    continue;
                }
              
                Coordinates position = GetCoordinates(nodes[dir.From], nodes, visited);
                if (position == null)
                {
                    continue;
                }
                node.Position = new Coordinates(position.X + dir.X, position.Y + dir.Y);
                return node.Position;
            }

            if (dir.Type == DirectionType.Between)
            {
                if (!nodes.ContainsKey(dir.From) || !nodes.ContainsKey(dir.To))
                {
                    continue;
                }

                Coordinates positionFrom = GetCoordinates(nodes[dir.From], nodes, visited);
                Coordinates positionTo = GetCoordinates(nodes[dir.To], nodes, visited);

                if (positionTo == null || positionFrom == null)
                {
                    continue;
                }

                int newX = positionFrom.X > positionTo.X ? positionTo.X + (positionFrom.X - positionTo.X) / 2
                    : positionFrom.X + (positionTo.X - positionFrom.X) / 2;
                int newY = positionFrom.Y > positionTo.Y ? positionTo.Y + (positionFrom.Y - positionTo.Y) / 2
                    : positionFrom.Y + (positionTo.Y - positionFrom.Y) / 2;

                node.Position = new Coordinates(newX, newY);
                return node.Position;
            }

            if (dir.Type == DirectionType.NextInLine)
            {
                if (!nodes.ContainsKey(dir.From) || !nodes.ContainsKey(dir.To))
                {
                    continue;
                }

                Coordinates positionFrom = GetCoordinates(nodes[dir.From], nodes, visited);
                Coordinates positionTo = GetCoordinates(nodes[dir.To], nodes, visited);

                if (positionTo == null || positionFrom == null)
                {
                    continue;
                }

                node.Position = new Coordinates(positionFrom.X + 2*positionTo.X, positionFrom.Y + 2 * positionTo.Y);
                return node.Position;
            }


        }
        return null;
    }
}

public record Node(string Location, Coordinates Position, List<Direction> Directions)
{
    public Coordinates Position { get; set; } = Position;
}

public record Direction(
    string RawInput,
    string Location, 
    DirectionType Type, 
    int X, 
    int Y, 
    string From, 
    string To
)
{
    public static Direction Parse(string input)
    {
        string patternCoordinates = "(.+) is at (.+),(.+)";
        string patternOffset = "(.+) is (.+),(.+) from (.+)";
        string patternBetween = "(.+) is between (.+) and (.+)";

        Match matchCoordinates = Regex.Match(input, patternCoordinates);
        if (matchCoordinates.Success)
        {
            return new Direction(
                input,
                matchCoordinates.Groups[1].Value,
                DirectionType.Coordinates,
                int.Parse(matchCoordinates.Groups[2].Value),
                int.Parse(matchCoordinates.Groups[3].Value),
                null,
                null
            );
        }

        Match matchOffset = Regex.Match(input, patternOffset);
        if (matchOffset.Success)
        {
            return new Direction(
                input,
                matchOffset.Groups[1].Value,
                DirectionType.Offset,
                int.Parse(matchOffset.Groups[2].Value),
                int.Parse(matchOffset.Groups[3].Value),
                matchOffset.Groups[4].Value,
                null
            );
        }

        Match matchBetween = Regex.Match(input, patternBetween);
        if (matchBetween.Success)
        {
            return new Direction(
                input,
                matchBetween.Groups[1].Value,
                DirectionType.Between,
                0,
                0,
                matchBetween.Groups[2].Value,
                matchBetween.Groups[3].Value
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
    Between,
    NextInLine
}
