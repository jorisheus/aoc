using System.Drawing;
using System.Text.RegularExpressions;

public class HelperDay16 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);

        var valves = Initialize(lines);
        var sys = new PipeSystem(valves);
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

public record Action(ActionType Type, Valve Valve, int remainingMinutes)
{
    public int Value => Type == ActionType.Open ? Valve.Rate * remainingMinutes : 0;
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

    public PipeSystem(List<Valve> valves, int minutes = 30)
    {
        _valves = valves;
        _minutes = minutes;
    }

    public Path FindBestOne()
    {
        var valvesToOpen = _valves.Where(v => v.Rate > 0).OrderByDescending(v => v.Rate).ToArray();
        var startValve = _valves.Single(v => v.Name == "AA");

        // Starting points
        var reachable = _valves.Where(v => v.Rate > 0)
            .Select(v => new Tuple<ValveVisitor?, Valve>(FindPathToDestination(startValve, v, 20), v))
            .Where(r => r.Item1 != null)
            .Select(r => new Path(30).MoveAndOpen(r.Item1!))
            .OrderByDescending(r => r.RemainingMinutes)
            .ToList();

        Path highestPath = new Path(30);
        while (reachable.Count > 0)
        {
            var highestThisRound = reachable.MaxBy(r => r.Value);
            if (highestThisRound.Value > highestPath.Value)
                highestPath = highestThisRound;
            Console.WriteLine($"Round with {reachable.Count} possible paths with highest score {highestThisRound.Value} ({highestPath.Value}), opened {highestThisRound.Actions.Count(a => a.Type == ActionType.Open)} and path {highestThisRound.PathString}");

            reachable = reachable.Where(r => r.RemainingMinutes > 0).ToList();
            var result = GetNextStops(reachable, 30);
            reachable = result;
        }

        return highestPath;
    }

    private List<Path> GetNextStops(List<Path> reachable, int maxTotalSteps)
    {
        return reachable.SelectMany(path =>
            _valves.Where(v => v.Rate > 0 && !path.Actions.Any(pa => pa.Type == ActionType.Open && pa.Valve == v))
                .Select(v => FindPathToDestination(path.Actions[^1].Valve, v, maxTotalSteps))
                .Where(r => r != null)
                .Select(path.MoveAndOpen!)
                .ToList()
        ).Where(p => p.Actions.Count <= maxTotalSteps).OrderByDescending(p => p.RemainingMinutes).ToList();
    }
    
    public void GetBestPathToValves(Path path, List<Valve> valvesToOpen)
    {
        var current = path.Actions[^1].Valve;

        while (valvesToOpen.Any())
        {
            var remaining = new Queue<Valve>(valvesToOpen);
            int itemsResolved = 0;
            while(remaining.Any())
            {
                var nextValve = remaining.Dequeue();
                if (path.RemainingMinutes <= 0)
                    return; // Can't go further.
            
                var visitor = FindPathToDestination(current, nextValve, path.RemainingMinutes);
                if (visitor != null)
                {
                    path.MoveAndOpen(visitor);

                    itemsResolved++;
                    valvesToOpen.Remove(nextValve);
                    current = visitor.Valve;
                }
                
                //Continue with the next best one
            }
            if(itemsResolved == 0)
                break;
        }
    }

    public Path? FindBestPath(Valve startValve, List<Valve> valvesToOpen)
    {
        var current = startValve;
        var actionPath = new Path(30);

        while (valvesToOpen.Any())
        {
            var remaining = new Queue<Valve>(valvesToOpen);
            int itemsResolved = 0;
            while(remaining.Any())
            {
                var nextValve = remaining.Dequeue();
                if (actionPath.RemainingMinutes <= 0)
                    return actionPath; // Can't go further.
            
                var path = FindPathToDestination(current, nextValve, actionPath.RemainingMinutes);
                if (path != null && path.Score < 4)
                {
                    foreach (var valve in path.Path.Skip(1))
                    {
                        actionPath.AddAction(ActionType.Move, valve);
                    }

                    itemsResolved++;
                    valvesToOpen.Remove(nextValve);
                    actionPath.AddAction(ActionType.Open, path.Valve);
                    current = path.Valve;
                }
                
                //Continue with the next best one
            }
            if(itemsResolved == 0)
                break;
        }
        

        return actionPath;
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
    
    static IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> list, int length)
    {
        if (length == 1) return list.Select(t => new T[] { t });

        return GetPermutations(list, length - 1)
            .SelectMany(t => list.Where(e => !t.Contains(e)),
                (t1, t2) => t1.Concat(new T[] { t2 }));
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

    /*
Valve AA has flow rate=0; tunnels lead to valves DD, II, BB
Valve BB has flow rate=13; tunnels lead to valves CC, AA
Valve CC has flow rate=2; tunnels lead to valves DD, BB
Valve DD has flow rate=20; tunnels lead to valves CC, AA, EE
Valve EE has flow rate=3; tunnels lead to valves FF, DD
Valve FF has flow rate=0; tunnels lead to valves EE, GG
Valve GG has flow rate=0; tunnels lead to valves FF, HH
Valve HH has flow rate=22; tunnel leads to valve GG
Valve II has flow rate=0; tunnels lead to valves AA, JJ
Valve JJ has flow rate=21; tunnel leads to valve II
         */
    public Path? FindBestPath(Path path)
    {
        if (path.RemainingMinutes == 1)
        {
            if(path.Value > 0)
                path.AddAction(ActionType.Open, this);
            return path;
        }

        var possiblePaths = new List<Path> {path};
        possiblePaths.AddRange(Connections.Select(path.MoveToAndFindBest).Where(p => p != null)!);
        //Add myself as an option, if not already present.
        if (Rate > 0 && path.AddAction(ActionType.Open, this))
        {
            var possiblePathsWithOpen = Connections.Select(path.MoveToAndFindBest).Where(p => p != null).ToList();
            possiblePaths.AddRange(possiblePathsWithOpen!); 
        }
        
        var bestPath = possiblePaths.MaxBy(p => p.Value);
        return bestPath;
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

    private string _lastMoves = "";

    public Path(int remainingMinutes)
    {
        _startMinutes = remainingMinutes;
        Actions = new List<Action>();
    }

    private Path(int startMinutes, List<Action> actions, string lastMoves)
    {                                                
        _startMinutes = startMinutes;                
        Actions = actions.ToList();
        Value = Actions.Sum(a => a.Value);
        PathString = string.Join(null, Actions.Select(a => a.Valve.Name));
        _lastMoves = lastMoves;
    }                                                
                                                     
    public bool AddAction(ActionType type, Valve valve)
    {
        //if (type == ActionType.Open && Actions.Exists(a => a.Type == ActionType.Open && a.Valve == valve)) return false;
        if (RemainingMinutes < 1) return false;
        Actions.Add(new Action(type, valve, RemainingMinutes - 1));  
        Value = Actions.Sum(a => a.Value);
        PathString = string.Join(null, Actions.Select(a => a.Valve.Name));
        /*if (type == ActionType.Move)
            _lastMoves += valve.Name;
        else
            _lastMoves = "";*/
        return true;
    }

    public Path MoveAndOpen(ValveVisitor visitor)
    {
        if (visitor == null) return this;
        var p = new Path(_startMinutes, Actions, _lastMoves);
        foreach (var valve in visitor.Path.Skip(1))
        {
            p.AddAction(ActionType.Move, valve);
        }
        p.AddAction(ActionType.Open, visitor.Valve);
        return p;
    }

    public string PathString { get; private set; } = "";

    public bool ContainsOpenedItem(Valve valve) => Actions.Any(a => a.Type == ActionType.Open && a.Valve == valve);

    public Path? MoveToAndFindBest(Valve valve)
    {
        //see if it makes sense
        /*if (Actions.Any() && PathString.Contains($"{Actions.Last().Valve.Name}{valve.Name}"))
            return null;*/

        // Moving in circles
        if (_lastMoves.Contains(valve.Name))
            return null;

        if (_lastMoves.Length > 2) // Five moves
            return null; // Too much moving around.
        
        var p = new Path(_startMinutes, Actions, _lastMoves);
        p.AddAction(ActionType.Move, valve);
        return valve.FindBestPath(p);
    }
    
    

    public int Value { get; private set; }
}