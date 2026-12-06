using Spectre.Console;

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
        Dictionary<int, HashSet<int>> graph = BuildGraph();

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
        Dictionary<int, HashSet<int>> graph = BuildGraph();
        int gridSideLength = (int)Math.Sqrt(graph.Count);

        int[,] grid = new int[gridSideLength, gridSideLength];

        // build diagonal
        var nextNode = graph.First(x => x.Value.Count == 2);
        graph.Remove(nextNode.Key);
        grid[0, 0] = nextNode.Key;

        for (int i = 1; i < gridSideLength; ++i)
        {
            int val1 = nextNode.Value.First();
            int val2 = nextNode.Value.Skip(1).First();
            nextNode = graph.First(x =>
                x.Value.Contains(val1)
                && x.Value.Contains(val2)
            );
            nextNode.Value.Remove(val1);
            nextNode.Value.Remove(val2);
            graph.Remove(nextNode.Key);
            grid[i, i] = nextNode.Key;
        }

        // top half
        for (int d = 0; d < gridSideLength; ++d)
        {
            for (int i = 0, j = d + 1; j < gridSideLength; ++i, ++j)
            {
                if (grid[i, j] != 0)
                {
                    continue;
                }
                int val1 = grid[i, j - 1];
                int val2 = grid[i + 1, j];
                nextNode = graph.First(x =>
                     x.Value.Contains(val1)
                     && x.Value.Contains(val2)
                     && (i == 0 || x.Value.Contains(grid[i - 1, j]))
                 );
                nextNode.Value.Remove(val1);
                nextNode.Value.Remove(val2);
                if (i != 0)
                {
                    nextNode.Value.Remove(grid[i - 1, j]);
                }
                graph.Remove(nextNode.Key);
                grid[i, j] = nextNode.Key;

                if (nextNode.Value.Count == 1)
                {
                    grid[i, j + 1] = nextNode.Value.First();
                    graph[nextNode.Value.First()].Remove(nextNode.Key);
                    nextNode.Value.Clear();
                }
            }
        }

        // bottom half
        for (int d = 0; d < gridSideLength; ++d)
        {
            for (int i = d + 1, j = d; j >= 0 && i < gridSideLength; ++i, --j)
            {
                if (grid[i, j] != 0)
                {
                    continue;
                }
                int val1 = grid[i - 1, j];
                int val2 = grid[i, j + 1];
                nextNode = graph.First(x =>
                     x.Value.Contains(val1)
                     && x.Value.Contains(val2)
                     && (j == 0 || x.Value.Contains(grid[i, j - 1]))
                 );
                nextNode.Value.Remove(val1);
                nextNode.Value.Remove(val2);
                if (j != 0)
                {
                    nextNode.Value.Remove(grid[i, j - 1]);
                }
                graph.Remove(nextNode.Key);
                grid[i, j] = nextNode.Key;

                if (nextNode.Value.Count == 1)
                {
                    grid[i + 1, j] = nextNode.Value.First();
                    graph[nextNode.Value.First()].Remove(nextNode.Key);
                    nextNode.Value.Clear();
                }
            }
        }

        // transform and find
        int oneExpectedI = 47;
        int oneExpectedJ = 30;
        int twoExpectedI = 29;
        int twoExpectedJ = 59;
        int threeExpectedI = 56;
        int threeExpectedJ = 35;

        int iExpectedDiffOneToTwo = twoExpectedI - oneExpectedI;
        int jExpectedDiffOneToTwo = twoExpectedJ - oneExpectedJ;

        int iExpectedDiffOneToThree = threeExpectedI - oneExpectedI;
        int jExpectedDiffOneToThree = threeExpectedJ - oneExpectedJ;

        int iExpectedDiffThreeToTwo = twoExpectedI - threeExpectedI;
        int jExpectedDiffThreeToTwo = twoExpectedJ - threeExpectedJ;


        int targetI = -1, targetJ = -1;
        int oneI = -1, oneJ = -1;

        bool correctRotation = false;
        int rotations = 0;

        for (int i = 0; i < 2; ++i)
        {
            if (i == 1)
            {
                grid = MirrorHorizontally(grid);
            }
            do
            {
                grid = Rotate90Degrees(grid);

                (oneI, oneJ) = GetCoordinates(grid, 1);
                (int twoI, int twoJ) = GetCoordinates(grid, 2);
                (int threeI, int threeJ) = GetCoordinates(grid, 3);
                (targetI, targetJ) = GetCoordinates(grid, 2026);

                int iDiffOneToTwo = twoI - oneI;
                int jDiffOneToTwo = twoJ - oneJ;

                int iDiffOneToThree = threeI - oneI;
                int jDiffOneToThree = threeJ - oneJ;

                int iDiffThreeToTwo = twoI - threeI;
                int jDiffThreeToTwo = twoJ - threeJ;

                correctRotation = iExpectedDiffOneToTwo == iDiffOneToTwo
                    && jExpectedDiffOneToTwo == jDiffOneToTwo
                    && iExpectedDiffOneToThree == iDiffOneToThree
                    && jExpectedDiffOneToThree == jDiffOneToThree
                    && iExpectedDiffThreeToTwo == iDiffThreeToTwo
                    && jExpectedDiffThreeToTwo == jDiffThreeToTwo;

                rotations++;
            }
            while (!correctRotation && rotations < 4);
            if (correctRotation)
            {
                break;
            }
        }

        if (!correctRotation)
        {
            return new ValueTask<string>("error");
        }

        int diffI = oneExpectedI - oneI;
        int diffJ = oneExpectedJ - oneJ;

        targetI += diffI;
        targetJ += diffJ;


        return new ValueTask<string>($"{targetI},{targetJ}");
    }

    private (int i, int j) GetCoordinates(int[,] grid, int value)
    {
        for (int i = 0; i < grid.GetLength(0); ++i)
        {
            for (int j = 0; j < grid.GetLength(1); ++j)
            {
                if (grid[i, j] == value)
                {
                    return (i, j);
                }
            }
        }
        throw new InvalidOperationException("item not found in grid.");
    }

    private Dictionary<int, HashSet<int>> BuildGraph()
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

        return graph;
    }

    private int[,] Rotate90Degrees(int[,] grid)
    {
        int[,] result = new int[grid.GetLength(0), grid.GetLength(1)];
        for (int i = 0; i < grid.GetLength(0); ++i)
        {
            for (int j = 0; j < grid.GetLength(1); ++j)
            {
                result[i, j] = grid[j, i];
            }
        }

        for (int i = 0; i < grid.GetLength(0); ++i)
        {
            for (int j = 0; j < grid.GetLength(1) / 2; ++j)
            {
                int temp = result[i, j];
                result[i, j] = result[i, grid.GetLength(1) - j - 1];
                result[i, grid.GetLength(1) - j - 1] = temp;
            }
        }

        return result;
    }

    private int[,] MirrorHorizontally(int[,] grid)
    {
        int[,] result = new int[grid.GetLength(0), grid.GetLength(1)];
        for (int i = 0; i < grid.GetLength(0); ++i)
        {
            for (int j = 0; j < grid.GetLength(1); ++j)
            {
                result[i, j] = grid[i, j];
            }
        }

        for (int i = 0; i < grid.GetLength(0); ++i)
        {
            for (int j = 0; j < grid.GetLength(1) / 2; ++j)
            {
                int temp = result[i, j];
                result[i, j] = result[i, grid.GetLength(1) - j - 1];
                result[i, grid.GetLength(1) - j - 1] = temp;
            }
        }

        return result;
    }
}
