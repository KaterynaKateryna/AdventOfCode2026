using System.Drawing;
using System.Xml.Linq;

namespace AdventOfCodeDay09;

internal class Day09 : BaseDay
{
    private readonly char[][] _input;

    public Day09()
    {
        _input = File.ReadAllLines(InputFilePath).Select(x => x.ToCharArray()).ToArray();
    }

    public override ValueTask<string> Solve_1()
    {
        Dictionary<Coordinates, SoftServeNode> nodes = BuildGraph();
        SoftServeNode nextNodeToSolve = null;
        do
        {
            nextNodeToSolve = nodes.Values.FirstOrDefault(x =>
                x.Type == NodeType.Damage &&
                (x.SurroundingConnectionStatuses.Count(c => c == ConnectionStatus.Connected) == 2 ||
                x.SurroundingConnectionStatuses.Count(c => c == ConnectionStatus.Unknown || c == ConnectionStatus.Connected) == 2)
            );
            if (nextNodeToSolve != null)
            {
                SolveNode(nextNodeToSolve);
            }
        }
        while (nextNodeToSolve != null);

        long sum = nodes.Values.Where(x => x.Type == NodeType.Trace).Sum(x => x.PrintCost());

        // display 
        /*for (int i = 0; i < _input.Length; ++i)
        {
            for (int j = 0; j < _input[i].Length; ++j)
            {
                Console.Write(nodes[new Coordinates(j, i)].Value);
            }
            Console.Write("\n");
        }*/

        return new ValueTask<string>(sum.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        Dictionary<Coordinates, SoftServeNode> nodes = BuildGraph();
        SoftServeNode nextNodeToSolve = null;
        do
        {
            nextNodeToSolve = nodes.Values.FirstOrDefault(x =>
                x.Type == NodeType.Damage &&
                (x.SurroundingConnectionStatuses.Count(c => c == ConnectionStatus.Connected) == 2 ||
                x.SurroundingConnectionStatuses.Count(c => c == ConnectionStatus.Unknown || c == ConnectionStatus.Connected) == 2)
            );
            if (nextNodeToSolve != null)
            {
                SolveNode(nextNodeToSolve);
            }
        }
        while (nextNodeToSolve != null);

        bool success = Visit2(Direction.Left, nodes[new Coordinates(0, 0)], nodes);
        if (!success)
        {
            return new ValueTask<string>("error");
        }

        long sum = nodes.Values.Where(x => x.Type == NodeType.Trace).Sum(x => x.PrintCost());

        // display 
        for (int i = 0; i < _input.Length; ++i)
        {
            for (int j = 0; j < _input[i].Length; ++j)
            {
                Console.Write(nodes[new Coordinates(j, i)].Value);
            }
            Console.Write("\n");
        }

        return new ValueTask<string>(sum.ToString());
    }

    private bool Visit(Direction from, SoftServeNode node, Dictionary<Coordinates, SoftServeNode> nodes, Stack<SoftServeNode> visited)
    {
        if (visited.Any() && node.Position == visited.Last().Position)
        {
            // success
            if (nodes.All(x => x.Value.Type != NodeType.Damage) && nodes.Count(x => x.Value.Type == NodeType.Trace) == visited.Count())
            {
                return true;
            }
            return false;
        }

        if (node.Type == NodeType.Damage)
        {
            bool found = false;
            foreach (char trace in _traces)
            {
                if (trace == '-' && (from == Direction.Left || from == Direction.Right))
                {
                    node.Value = '-';
                    node.Type = NodeType.Trace;
                    found = Visit(from, node, nodes, visited);
                }
                else if (trace == '|' && (from == Direction.Top || from == Direction.Bottom))
                {
                    node.Value = '|';
                    node.Type = NodeType.Trace;
                    found = Visit(from, node, nodes, visited);
                }
                else if (trace == '7' && (from == Direction.Left || from == Direction.Bottom))
                {
                    node.Value = '7';
                    node.Type = NodeType.Trace;
                    found = Visit(from, node, nodes, visited);
                }
                else if (trace == 'F' && (from == Direction.Right || from == Direction.Bottom))
                {
                    node.Value = 'F';
                    node.Type = NodeType.Trace;
                    found = Visit(from, node, nodes, visited);
                }
                else if (trace == 'J' && (from == Direction.Left || from == Direction.Top))
                {
                    node.Value = 'J';
                    node.Type = NodeType.Trace;
                    found = Visit(from, node, nodes, visited);
                }
                else if (trace == 'L' && (from == Direction.Right || from == Direction.Top))
                {
                    node.Value = 'L';
                    node.Type = NodeType.Trace;
                    found = Visit(from, node, nodes, visited);
                }


                if (found)
                {
                    return found;
                }

                if (!found)
                {
                    node.Value = '.';
                    node.Type = NodeType.Damage;
                }
            }
        }

        if (node.Type == NodeType.Trace)
        {
            visited.Push(node);

            bool found = false;
            if (
                node.LeftConnectionStatus == ConnectionStatus.Connected
                && node.LeftConnection != null
                && node.LeftConnection.RightConnectionStatus != ConnectionStatus.Obstructed
                && from != Direction.Left)
            {
                SoftServeNode nextNode = nodes[new Coordinates(node.Position.X - 1, node.Position.Y)];
                found = Visit(Direction.Right, nextNode, nodes, visited);
            }
            else if (
                node.TopConnectionStatus == ConnectionStatus.Connected
                && node.TopConnection != null
                && node.TopConnection.BottomConnectionStatus != ConnectionStatus.Obstructed
                && from != Direction.Top)
            {
                SoftServeNode nextNode = nodes[new Coordinates(node.Position.X, node.Position.Y - 1)];
                found = Visit(Direction.Bottom, nextNode, nodes, visited);
            }
            else if (
                node.RightConnectionStatus == ConnectionStatus.Connected
                && node.RightConnection != null
                && node.RightConnection.LeftConnectionStatus != ConnectionStatus.Obstructed
                && from != Direction.Right)
            {
                SoftServeNode nextNode = nodes[new Coordinates(node.Position.X + 1, node.Position.Y)];
                found = Visit(Direction.Left, nextNode, nodes, visited);
            }
            else if (
                node.BottomConnectionStatus == ConnectionStatus.Connected
                && node.BottomConnection != null
                && node.BottomConnection.TopConnectionStatus != ConnectionStatus.Obstructed
                && from != Direction.Bottom)
            {
                SoftServeNode nextNode = nodes[new Coordinates(node.Position.X, node.Position.Y + 1)];
                found = Visit(Direction.Top, nextNode, nodes, visited);
            }

            if (!found)
            {
                visited.Pop();
                return false;
            }
            return found;
        }

        return false;
    }

    private bool Visit2(Direction from, SoftServeNode start, Dictionary<Coordinates, SoftServeNode> nodes)
    {
        HashSet<SoftServeNode> visited = new HashSet<SoftServeNode>();
        Stack<(Direction, SoftServeNode)> stack = new Stack<(Direction, SoftServeNode)>();
        stack.Push((from, start));

        while (stack.Any())
        {
            (from, var node) = stack.Pop();
            if (node.Type == NodeType.Trace)
            {
                nodes[node.Position] = node;
            }

            if (visited.Any() && node.Position == start.Position)
            {
                // success
                if (nodes.All(x => x.Value.Type != NodeType.Damage) && nodes.Count(x => x.Value.Type == NodeType.Trace) == visited.Count())
                {
                    return true;
                }
                continue;
            }

            if (node.Type == NodeType.Damage)
            {
                foreach (char trace in _traces)
                {
                    if (trace == '-' && (from == Direction.Left || from == Direction.Right))
                    {
                        stack.Push((from, new SoftServeNode()
                        {
                            Value = '-',
                            Type = NodeType.Trace,
                            LeftConnection = node.LeftConnection,
                            RightConnection = node.RightConnection,
                            TopConnection = node.TopConnection,
                            BottomConnection = node.BottomConnection,
                            Position = node.Position
                        }));
                    }
                    else if (trace == '|' && (from == Direction.Top || from == Direction.Bottom))
                    {
                        stack.Push((from, new SoftServeNode()
                        {
                            Value = '|',
                            Type = NodeType.Trace,
                            LeftConnection = node.LeftConnection,
                            RightConnection = node.RightConnection,
                            TopConnection = node.TopConnection,
                            BottomConnection = node.BottomConnection,
                            Position = node.Position
                        }));
                    }
                    else if (trace == '7' && (from == Direction.Left || from == Direction.Bottom))
                    {
                        stack.Push((from, new SoftServeNode()
                        {
                            Value = '7',
                            Type = NodeType.Trace,
                            LeftConnection = node.LeftConnection,
                            RightConnection = node.RightConnection,
                            TopConnection = node.TopConnection,
                            BottomConnection = node.BottomConnection,
                            Position = node.Position
                        }));
                    }
                    else if (trace == 'F' && (from == Direction.Right || from == Direction.Bottom))
                    {
                        stack.Push((from, new SoftServeNode()
                        {
                            Value = 'F',
                            Type = NodeType.Trace,
                            LeftConnection = node.LeftConnection,
                            RightConnection = node.RightConnection,
                            TopConnection = node.TopConnection,
                            BottomConnection = node.BottomConnection,
                            Position = node.Position
                        }));
                    }
                    else if (trace == 'J' && (from == Direction.Left || from == Direction.Top))
                    {
                        stack.Push((from, new SoftServeNode()
                        {
                            Value = 'J',
                            Type = NodeType.Trace,
                            LeftConnection = node.LeftConnection,
                            RightConnection = node.RightConnection,
                            TopConnection = node.TopConnection,
                            BottomConnection = node.BottomConnection,
                            Position = node.Position
                        }));
                    }
                    else if (trace == 'L' && (from == Direction.Right || from == Direction.Top))
                    {
                        stack.Push((from, new SoftServeNode()
                        {
                            Value = 'L',
                            Type = NodeType.Trace,
                            LeftConnection = node.LeftConnection,
                            RightConnection = node.RightConnection,
                            TopConnection = node.TopConnection,
                            BottomConnection = node.BottomConnection,
                            Position = node.Position
                        }));
                    }
                }
            }
            else if (node.Type == NodeType.Trace)
            {
                visited.Add(node);

                if (
                    node.LeftConnectionStatus == ConnectionStatus.Connected
                    && node.LeftConnection != null
                    && node.LeftConnection.RightConnectionStatus != ConnectionStatus.Obstructed
                    && from != Direction.Left)
                {
                    SoftServeNode nextNode = nodes[new Coordinates(node.Position.X - 1, node.Position.Y)];
                    from = Direction.Right;

                    stack.Push((from, nextNode));
                }
                else if (
                    node.TopConnectionStatus == ConnectionStatus.Connected
                    && node.TopConnection != null
                    && node.TopConnection.BottomConnectionStatus != ConnectionStatus.Obstructed
                    && from != Direction.Top)
                {
                    SoftServeNode nextNode = nodes[new Coordinates(node.Position.X, node.Position.Y - 1)];
                    from = Direction.Bottom;

                    stack.Push((from, nextNode));
                }
                else if (
                    node.RightConnectionStatus == ConnectionStatus.Connected
                    && node.RightConnection != null
                    && node.RightConnection.LeftConnectionStatus != ConnectionStatus.Obstructed
                    && from != Direction.Right)
                {
                    SoftServeNode nextNode = nodes[new Coordinates(node.Position.X + 1, node.Position.Y)];
                    from = Direction.Left;

                    stack.Push((from, nextNode));
                }
                else if (
                    node.BottomConnectionStatus == ConnectionStatus.Connected
                    && node.BottomConnection != null
                    && node.BottomConnection.TopConnectionStatus != ConnectionStatus.Obstructed
                    && from != Direction.Bottom)
                {
                    SoftServeNode nextNode = nodes[new Coordinates(node.Position.X, node.Position.Y + 1)];
                    from = Direction.Top;

                    stack.Push((from, nextNode));
                }
            }

        }
        return false;
    }

    private List<char> _traces = new List<char> { '-', '|', 'L', 'J', 'F', '7' };

    private void SolveNode(SoftServeNode node)
    {
        // two connected
        if (node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Connected
            && node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Connected)
        {
            node.Value = 'J';

        }
        else if (node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Connected
            && node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Connected)
        {
            node.Value = '-';

        }
        else if (node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Connected 
            && node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Connected)
        {
            node.Value = '7';

        }
        else if (node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Connected
            && node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Connected)
        {
            node.Value = 'L';

        }
        else if (node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Connected
            && node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Connected)
        {
            node.Value = '|';

        }
        else if (node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Connected
            && node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Connected)
        {
            node.Value = 'F';

        }
        // one or zero connected
        else if ((node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Connected || node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Unknown)
            && (node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Connected || node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Unknown))
        {
            node.Value = 'J';

        }
        else if ((node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Connected || node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Unknown)
            && (node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Connected || node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Unknown))
        {
            node.Value = '-';

        }
        else if ((node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Connected || node.LeftConnection?.RightConnectionStatus == ConnectionStatus.Unknown)
            && (node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Connected || node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Unknown))
        {
            node.Value = '7';

        }
        else if ((node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Connected || node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Unknown)
            && (node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Connected || node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Unknown))
        {
            node.Value = 'L';

        }
        else if ((node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Connected || node.TopConnection?.BottomConnectionStatus == ConnectionStatus.Unknown)
            && (node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Connected || node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Unknown))
        {
            node.Value = '|';

        }
        else if ((node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Connected || node.RightConnection?.LeftConnectionStatus == ConnectionStatus.Unknown)
            && (node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Connected || node.BottomConnection?.TopConnectionStatus == ConnectionStatus.Unknown))
        {
            node.Value = 'F';

        }

        node.Type = NodeType.Trace;
    }

    private Dictionary<Coordinates, SoftServeNode> BuildGraph()
    {
        Dictionary<Coordinates, SoftServeNode> nodes = new Dictionary<Coordinates, SoftServeNode>();

        for (int i = 0; i < _input.Length; ++i)
        {
            for (int j = 0; j < _input[i].Length; ++j)
            {
                NodeType type;
                switch (_input[i][j])
                {
                    case '.':
                        type = NodeType.Damage;
                        break;
                    case '#':
                        type = NodeType.Obstruction;
                        break;
                    default:
                        type = NodeType.Trace;
                        break;

                }
                var position = new Coordinates(j, i);
                nodes[position] = new SoftServeNode
                {
                    Value = _input[i][j],
                    Type = type,
                    Position = position
                };
            }
        }

        foreach (var node in nodes.Values)
        {
            node.LeftConnection = node.Position.X > 0 ? nodes[new Coordinates(node.Position.X - 1, node.Position.Y)] : null;
            node.RightConnection = node.Position.X < _input[0].Length - 1 ? nodes[new Coordinates(node.Position.X + 1, node.Position.Y)] : null;
            node.TopConnection = node.Position.Y > 0 ? nodes[new Coordinates(node.Position.X, node.Position.Y - 1)] : null;
            node.BottomConnection = node.Position.Y < _input.Length - 1 ? nodes[new Coordinates(node.Position.X, node.Position.Y + 1)] : null;
        }

        return nodes;
    }
}

public class SoftServeNode
{
    private char _value;
    public char Value 
    {
        get { return _value; }
        set 
        { 
            _value = value;
            switch (value)
            {
                case '.':
                    LeftConnectionStatus = ConnectionStatus.Unknown;
                    TopConnectionStatus = ConnectionStatus.Unknown;
                    RightConnectionStatus = ConnectionStatus.Unknown;
                    BottomConnectionStatus = ConnectionStatus.Unknown;
                    break;
                case '#':
                    LeftConnectionStatus = ConnectionStatus.Obstructed;
                    TopConnectionStatus = ConnectionStatus.Obstructed;
                    RightConnectionStatus = ConnectionStatus.Obstructed;
                    BottomConnectionStatus = ConnectionStatus.Obstructed;
                    break;
                case '|':
                    LeftConnectionStatus = ConnectionStatus.Obstructed;
                    TopConnectionStatus = ConnectionStatus.Connected;
                    RightConnectionStatus = ConnectionStatus.Obstructed;
                    BottomConnectionStatus = ConnectionStatus.Connected;
                    break;
                case '-':
                    LeftConnectionStatus = ConnectionStatus.Connected;
                    TopConnectionStatus = ConnectionStatus.Obstructed;
                    RightConnectionStatus = ConnectionStatus.Connected;
                    BottomConnectionStatus = ConnectionStatus.Obstructed;
                    break;
                case 'F':
                    LeftConnectionStatus = ConnectionStatus.Obstructed;
                    TopConnectionStatus = ConnectionStatus.Obstructed;
                    RightConnectionStatus = ConnectionStatus.Connected;
                    BottomConnectionStatus = ConnectionStatus.Connected;
                    break;
                case '7':
                    LeftConnectionStatus = ConnectionStatus.Connected;
                    TopConnectionStatus = ConnectionStatus.Obstructed;
                    RightConnectionStatus = ConnectionStatus.Obstructed;
                    BottomConnectionStatus = ConnectionStatus.Connected;
                    break;
                case 'L':
                    LeftConnectionStatus = ConnectionStatus.Obstructed;
                    TopConnectionStatus = ConnectionStatus.Connected;
                    RightConnectionStatus = ConnectionStatus.Connected;
                    BottomConnectionStatus = ConnectionStatus.Obstructed;
                    break;
                case 'J':
                    LeftConnectionStatus = ConnectionStatus.Connected;
                    TopConnectionStatus = ConnectionStatus.Connected;
                    RightConnectionStatus = ConnectionStatus.Obstructed;
                    BottomConnectionStatus = ConnectionStatus.Obstructed;
                    break;
            }
        }
    }

    public NodeType Type { get; set; }

    public ConnectionStatus LeftConnectionStatus { get; set; }
    public ConnectionStatus RightConnectionStatus { get; set; }
    public ConnectionStatus TopConnectionStatus { get; set; }
    public ConnectionStatus BottomConnectionStatus { get; set; }

    public SoftServeNode LeftConnection { get; set; }

    public SoftServeNode RightConnection { get; set; }

    public SoftServeNode BottomConnection { get; set; }

    public SoftServeNode TopConnection { get; set; }

    public List<ConnectionStatus> SurroundingConnectionStatuses => new List<ConnectionStatus> 
    { 
        LeftConnection?.RightConnectionStatus ?? ConnectionStatus.Obstructed, 
        RightConnection?.LeftConnectionStatus ?? ConnectionStatus.Obstructed, 
        BottomConnection?.TopConnectionStatus ?? ConnectionStatus.Obstructed, 
        TopConnection?.BottomConnectionStatus ?? ConnectionStatus.Obstructed
    };

    public Coordinates Position { get; set; }

    public long PrintCost()
    {
        long cost = 0;
        switch (Value)
        {
            case '|':
                cost = 2;
                break;
            case '-':
                cost = 3;
                break;
            case 'F':
                cost = 5;
                break;
            case '7':
                cost = 7;
                break;
            case 'L':
                cost = 11;
                break;
            case 'J':
                cost = 13;
                break;
        }
        int positionFactor = 1;
        positionFactor += Position.Y;
        positionFactor += Position.X * 1000;

        return cost * positionFactor;
    }
}

public enum NodeType
{ 
    Obstruction,
    Damage,
    Trace
}

public enum ConnectionStatus
{ 
    Connected,
    Obstructed,
    Unknown
}

public enum Direction
{ 
    Left,
    Right,
    Top,
    Bottom
}

public record Coordinates(int X, int Y);
