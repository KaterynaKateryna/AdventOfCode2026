namespace AdventOfCode;

internal class Day06 : BaseDay
{
    private readonly string[] _input;

    public Day06()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override ValueTask<string> Solve_1()
    {
        Dictionary<int, HashSet<int>> graph = new Dictionary<int, HashSet<int>>();
        foreach (string line in _input)
        {
            var parts = line.Split("-");
            int key = int.Parse(parts[0]);
            HashSet<int> values = parts[1].Split(",").Select(int.Parse).ToHashSet();

            if (graph.ContainsKey(key))
            {
                graph[key] = graph[key].Concat(values).ToHashSet();
            }
            else
            {
                graph[key] = values;
            }

            foreach (int value in values)
            {
                if (graph.ContainsKey(value))
                {
                    graph[value].Add(key);
                }
                else
                {
                    graph[value] = new HashSet<int> { key };
                }
            }
        }

        int gridSideLength = (int)Math.Sqrt(graph.Count);
        int middleOfTheGrid = gridSideLength / 2;

        var cornerNode = graph.First(x => x.Value.Count == 2);
        graph.Remove(cornerNode.Key);

        for (int i = 0; i < middleOfTheGrid; ++i)
        {
            int val1 = cornerNode.Value.First();
            int val2 = cornerNode.Value.Skip(1).First();
            var nextNode = graph.First(x => 
                x.Value.Contains(val1) 
                && x.Value.Contains(val2)
            );

            nextNode.Value.Remove(val1);
            nextNode.Value.Remove(val2);
            graph.Remove(nextNode.Key);

            cornerNode = nextNode;
        }


        return new ValueTask<string>(cornerNode.Key.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        return new ValueTask<string>();
    }
}
