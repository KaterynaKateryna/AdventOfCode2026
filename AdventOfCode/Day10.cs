namespace AdventOfCodeDay10;

internal class Day10 : BaseDay
{
    private readonly string[] _input;

    public Day10()
    {
        _input = File.ReadAllLines(InputFilePath).ToArray();
    }

    public override ValueTask<string> Solve_1()
    {

        List<List<string>> inputs = new List<List<string>>();
        List<string> current = new List<string>();
        for (int i = 0; i < _input.Length; ++i)
        {
            if (string.IsNullOrWhiteSpace(_input[i]))
            {
                inputs.Add(current);
                current = new List<string>();
            }
            else
            {
                current.Add(_input[i]);
            }
        }
        inputs.Add(current);


        long product = 1;
        foreach (List<string> input in inputs)
        {
            Dictionary<Coordinates, Node> nodes = BuildGraph(input);

            var robots = nodes.Values.Where(n => n.Value == '@').ToList();
            long sum = 0;
            foreach (Node robot in robots)
            {
                long res = GetShortestPath(robot, nodes);
                sum += res;
            }
            product *= sum;
        }
        return new ValueTask<string>(product.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>();
    }

    private int GetShortestPath(Node robot, Dictionary<Coordinates, Node> nodes)
    {
        Dictionary<Coordinates, int> distances = new Dictionary<Coordinates, int>();
        Queue<(Node, int)> toVisit = new Queue<(Node, int)>();
        toVisit.Enqueue((robot, 0));

        while (toVisit.Any())
        {
            var node = toVisit.Dequeue();

            if (distances.ContainsKey(node.Item1.Position) && distances[node.Item1.Position] <= node.Item2)
            {
                continue;
            }

            distances[node.Item1.Position] = node.Item2;

            var neighbours = GetNeightbours(node.Item1, nodes);
            if (neighbours.Any())
            {
                foreach (var n in neighbours)
                {
                    toVisit.Enqueue((n, node.Item2 + 1));
                }
            }
        }


        var shelters = nodes.Values.Where(n => n.Value == 'S');

        return shelters
            .Where(s => distances.ContainsKey(s.Position))
            .Select(s => (s.Position, distances[s.Position]))
            .OrderByDescending(x => x.Position.X)
            .First()
            .Item2;
    }

    private List<Node> GetNeightbours(Node node, Dictionary<Coordinates, Node> nodes)
    {
        List<Node> neighbours = new List<Node>();
        if (node.Position.X > 0)
        {
            var left = nodes[new Coordinates(node.Position.X - 1, node.Position.Y)];
            neighbours.Add(left);
        }
        if (node.Position.Y > 0)
        {
            var top = nodes[new Coordinates(node.Position.X, node.Position.Y - 1)];
            neighbours.Add(top);
        }
        if (nodes.ContainsKey(new Coordinates(node.Position.X + 1, node.Position.Y)))
        {
            var right = nodes[new Coordinates(node.Position.X + 1, node.Position.Y)];
            neighbours.Add(right);
        }
        if (nodes.ContainsKey(new Coordinates(node.Position.X, node.Position.Y + 1)))
        {
            var bottom = nodes[new Coordinates(node.Position.X, node.Position.Y + 1)];
            neighbours.Add(bottom);
        }

        return neighbours.Where(x => x.Value != '#').ToList();
    }

    private Dictionary<Coordinates, Node> BuildGraph(List<string> input)
    {
        Dictionary<Coordinates, Node> nodes = new Dictionary<Coordinates, Node>();

        for (int i = 0; i < input.Count; ++i)
        {
            for (int j = 0; j < input[i].Length; ++j)
            {
                var position = new Coordinates(j, i);
                nodes[position] = new Node
                {
                    Value = input[i][j],
                    Position = position
                };
            }
        }
        return nodes;
    }

}

public class Node
{
    public char Value { get; set; }

    public Coordinates Position { get; set; }
}

public record Coordinates(int X, int Y);
