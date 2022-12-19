using System.Drawing;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;

public class HelperDay16 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        /*var lines = input.Split(Environment.NewLine);

        var valves = Initialize(lines);
        var sys = new PipeSystem(valves);
        return sys.FindBestOne().Value.ToString();*/
        return SolvePuzzlePart2(input);

    }
    
    public string SolvePuzzlePart2(string input)
    {
        var lines = input.Split(Environment.NewLine);

        var valves = Initialize(lines);
        var sys = new PipeSystemTwoVisitors(valves, 26);
        return sys.FindBestOne().Value.ToString();

    }

    public static List<Valve> Initialize(string[] lines)
    {
        var valves = lines.Select(l => new Valve(l)).ToDictionary(v => v.Name, v => v);

        foreach (var valve in valves)
        {
            valve.Value.Connections = valve.Value.ConnectionNames.Select(cn => valves[cn]).ToArray();
        }

        return valves.Values.ToList();
    }
}

public record Action(ActionType Type, Valve Valve, int RemainingMinutes)
{
    public int Value => Type == ActionType.Open ? Valve.Rate * RemainingMinutes : 0;
};

public enum ActionType
{
    Move,
    Open
}

public class PipeSystem
{
    private readonly List<Valve> _valves;
    private readonly int _minutes;
    private readonly int _actors;

    public PipeSystem(List<Valve> valves, int minutes = 30, int actors = 1)
    {
        _valves = valves;
        _minutes = minutes;
        _actors = actors;
    }

    public Path FindBestOne()
    {
        var startValve = _valves.Single(v => v.Name == "AA");

        // Starting points
        var reachable = _valves.Where(v => v.Rate > 0)
            .Select(v => new Tuple<ValveVisitor?, Valve>(FindPathToDestination(startValve, v, 20), v))
            .Where(r => r.Item1 != null)
            .Select(r => new Path(_minutes).MoveAndOpen(r.Item1!))
            .OrderByDescending(r => r.RemainingMinutes)
            .ToList();

        Path highestPath = new Path(_minutes);
        while (reachable.Count > 0)
        {
            var highestThisRound = reachable.MaxBy(r => r.Value);
            if (highestThisRound.Value > highestPath.Value)
                highestPath = highestThisRound;
            Console.WriteLine($"Round with {reachable.Count} possible paths with highest score {highestThisRound.Value} ({highestPath.Value}), opened {highestThisRound.Actions.Count(a => a.Type == ActionType.Open)} and path {highestThisRound.PathString}");

            reachable = reachable.Where(r => r.RemainingMinutes > 0).OrderBy(r => r.RemainingMinutes).Take(100).ToList();
            var result = GetNextStops(reachable, _minutes);
            reachable = result;
        }

        return highestPath;
    }

    private List<Path> GetNextStops(List<Path> reachable, int maxTotalSteps)
    {
        return reachable.SelectMany(path =>
            _valves.Where(v => v is {Rate: > 0} && !path.Actions.Any(pa => pa.Type == ActionType.Open && pa.Valve == v))
                .Select(v => FindPathToDestination(path.Actions[^1].Valve, v, maxTotalSteps))
                .Where(r => r != null)
                .Select(path.MoveAndOpen!)
                .ToList()
        ).Where(p => p.Actions.Count <= maxTotalSteps).OrderByDescending(p => p.RemainingMinutes).ToList();
    }

    private ValveVisitor? FindPathToDestination(Valve current, Valve destination, int maxSteps)
    {
        var visited = new Dictionary<Valve, ValveVisitor>{ [current] = new ValveVisitor(current, Array.Empty<Valve>())};
        var tovisit = new Queue<ValveVisitor>(current.Connections.Select(c => new ValveVisitor(c, new[]{current})));
        var possiblePath = new List<ValveVisitor>();
        //find path to it.
        while (tovisit.Any())
        {
            var c = tovisit.Dequeue();
            
            if(c.Score >= maxSteps)
                continue;
            
            if (c.Valve == destination)
            {
                possiblePath.Add(c);
                continue;
            }

            if (visited.ContainsKey(c.Valve) && visited[c.Valve].Score <= c.Score)
                continue;

            c.Visited = true;
            visited.Add(c.Valve, c);
            foreach (var valve in c.Valve.Connections)
            {
                if(!visited.ContainsKey(valve) || visited[valve].Score > c.Score)
                    tovisit.Enqueue(new ValveVisitor(valve, c.Path));
            }
        }

        return possiblePath.MinBy(p => p.Score);
    }
}

public record DoublePath(Path One, Path Two)
{
    public int Value => One.Value + Two.Value;
    public int RemainingMinutesMin => Math.Min(One.RemainingMinutes, Two.RemainingMinutes);
    public int RemainingMinutesMax => Math.Max(One.RemainingMinutes, Two.RemainingMinutes);
    public IEnumerable<Valve> Opened => One.Opened.Union(Two.Opened);
}

public class PipeSystemTwoVisitors
{
    private readonly List<Valve> _valves;
    private readonly int _minutes;

    public PipeSystemTwoVisitors(List<Valve> valves, int minutes = 30)
    {
        _valves = valves;
        _minutes = minutes;
    }

    public DoublePath FindBestOne()
    {
        var startValve = _valves.Single(v => v.Name == "AA");

        // Starting points
        var reachableOne = _valves.Where(v => v.Rate > 0)
            .Select(v => new Tuple<ValveVisitor?, Valve>(FindPathToDestination(startValve, v, 20), v))
            .Where(r => r.Item1 != null)
            .Select(r => new Path(_minutes).MoveAndOpen(r.Item1!))
            .ToList();
        
        var reachableDouble = 
            reachableOne.SelectMany(otherPath => _valves.Where(v => v.Rate > 0 && !otherPath.Opened.Contains(v))
                    .Select(v => new Tuple<ValveVisitor?, Valve>(FindPathToDestination(startValve, v, 20), v))
                    .Where(r => r.Item1 != null)
                    .Select(r => new DoublePath(otherPath, new Path(_minutes).MoveAndOpen(r.Item1!))))
                .ToList();

        DoublePath highestPath = new DoublePath(new Path(_minutes), new Path(_minutes));
        while (reachableDouble.Count > 0)
        {
            var highestThisRound = reachableDouble.MaxBy(r => r.Value);
            if (highestThisRound.Value > highestPath.Value)
                highestPath = highestThisRound;
            Console.WriteLine($"Round with {reachableDouble.Count} possible paths with highest score {highestThisRound.Value} ({highestPath.Value}), opened {highestThisRound.Opened.Count()} and path {string.Join(",", highestThisRound.Opened.Select(o => o.Name)) }");

            reachableDouble = reachableDouble.Where(r => r.RemainingMinutesMax > 0).ToList();
            var result = GetNextStops(reachableDouble, _minutes);
            reachableDouble = result;
        }

        return highestPath;
    }

    private List<DoublePath> GetNextStops(List<DoublePath> reachable, int maxTotalSteps)
    {
        var first = reachable.SelectMany(path =>
            _valves.Where(v => v is {Rate: > 0} && !path.Opened.Contains(v))
                .Select(v => FindPathToDestination(path.One.Actions[^1].Valve, v, maxTotalSteps))
                .Where(r => r != null)
                .Select(r => path with {One = path.One.MoveAndOpen(r!)})
        ).ToList();
        
        return 
            first.SelectMany(path => _valves.Where(v => v is {Rate: > 0} && !path.Opened.Contains(v))
                    .Select(v => FindPathToDestination(path.Two.Actions[^1].Valve, v, maxTotalSteps))
                    .Where(r => r != null)
                    .Select(r => path with {Two = path.Two.MoveAndOpen(r!)}))
                .ToList();
    }

    private ValveVisitor? FindPathToDestination(Valve current, Valve destination, int maxSteps)
    {
        var visited = new Dictionary<Valve, ValveVisitor>{ [current] = new ValveVisitor(current, Array.Empty<Valve>())};
        var tovisit = new Queue<ValveVisitor>(current.Connections.Select(c => new ValveVisitor(c, new[]{current})));
        var possiblePath = new List<ValveVisitor>();
        //find path to it.
        while (tovisit.Any())
        {
            var c = tovisit.Dequeue();
            
            if(c.Score >= maxSteps)
                continue;
            
            if (c.Valve == destination)
            {
                possiblePath.Add(c);
                continue;
            }

            if (visited.ContainsKey(c.Valve) && visited[c.Valve].Score <= c.Score)
                continue;

            c.Visited = true;
            visited.Add(c.Valve, c);
            foreach (var valve in c.Valve.Connections)
            {
                if(!visited.ContainsKey(valve) || visited[valve].Score > c.Score)
                    tovisit.Enqueue(new ValveVisitor(valve, c.Path));
            }
        }

        return possiblePath.MinBy(p => p.Score);
    }
}

public class ValveVisitor
{
    public Valve Valve { get; }
    private Valve[] _path { get; }
    public Valve[] Path => _path.Union(new []{Valve}).ToArray();
    public int Score => _path.Length + 1;

    public ValveVisitor(Valve valve, Valve[] path)
    {
        Valve = valve;
        _path = path;
        Visited = false;
    }

    public bool Visited { get; set; }
}

public class Valve
{
    public Valve(string input)
    {
        var r = new Regex(@"Valve ([A-Z]{2}) has flow rate=(\d+); tunnels? leads? to valves? ([A-Z ,]+)");

        var m = r.Match(input);
        Name = m.Groups[1].Value;
        Rate = int.Parse(m.Groups[2].Value);
        ConnectionNames = m.Groups[3].Value.Split(", ");
        
    }

    public Valve[] Connections { get; set; }
    public string[] ConnectionNames { get; set; }

    public int Rate { get; set; }

    public string Name { get; set; }
}

public class Path
{
    private readonly int _startMinutes;
    public int RemainingMinutes => _startMinutes - Actions.Count;
    public List<Action> Actions { get; }
    
    public List<Valve> Opened { get; }

    private readonly string _lastMoves = "";

    public int Value { get; private set; }

    public string PathString { get; private set; } = "";

    public Path(int remainingMinutes)
    {
        _startMinutes = remainingMinutes;
        Actions = new List<Action>();
        Opened = new List<Valve>();
    }

    private Path(int startMinutes, List<Action> actions, List<Valve> opened, string lastMoves)
    {                                                
        _startMinutes = startMinutes;                
        Actions = actions.ToList();
        Opened = opened.ToList();
        Value = Actions.Sum(a => a.Value);
        PathString = string.Join(null, Actions.Select(a => a.Valve.Name));
        _lastMoves = lastMoves;
    }

    public void AddAction(ActionType type, Valve valve)
    {
        if (RemainingMinutes < 1) return;
        Actions.Add(new Action(type, valve, RemainingMinutes - 1));
        if(type == ActionType.Open) Opened.Add(valve);
        Value = Actions.Sum(a => a.Value);
        PathString = string.Join(null, Actions.Select(a => a.Valve.Name));
    }

    public Path MoveAndOpen(ValveVisitor visitor)
    {
        if (visitor == null) return this;
        var p = new Path(_startMinutes, Actions, Opened, _lastMoves);
        foreach (var valve in visitor.Path.Skip(1))
        {
            p.AddAction(ActionType.Move, valve);
        }
        p.AddAction(ActionType.Open, visitor.Valve);
        return p;
    }
}