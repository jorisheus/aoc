using System.Text.RegularExpressions;

namespace AOC22;

public class HelperDay19 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var result = Part2(input);

        return result.ToString();
    }
    
    private static int Part2(string input)
    {
        var blueprints = input.Split(Environment.NewLine).Select(Blueprint.Parse).Take(3);
        var bests = new Dictionary<Blueprint, Process>();

        foreach (var blueprint in blueprints)
        {
            var pb = new Stack<Tuple<Process, RobotType?>>();
            pb.Push(new Tuple<Process, RobotType?>(new Process(blueprint, 32), null));

            Process bestProcess = null;
            while (pb.Count > 0)
            {
                var next = pb.Pop();
                var p = next.Item1;
                RobotType? toBuild = next.Item2;
                while (p.Minute < p.Minutes)
                {
                    p.Tick(toBuild);
                    if (p.Minute == p.Minutes) break;

                    var buildTypes = p.CanBuild();
                    toBuild = null;
                    if (buildTypes.Count == 0) continue;

                    if (buildTypes.Count == 1)
                    {
                        pb.Push(new Tuple<Process, RobotType?>(p.Copy(), buildTypes[0]));
                    }
                    else
                    {
                        // Add first choice and add copy to the stack
                        foreach (var robotType in buildTypes)
                        {
                            pb.Push(new Tuple<Process, RobotType?>(p.Copy(), robotType));
                        }
                    }
                }

                if (bestProcess == null || p.Geode > bestProcess.Geode)
                {
                    bestProcess = p;

                    Console.WriteLine($"Blueprint {blueprint.Number}: New best with geodes {p.Geode}. In Stack {pb.Count}");
                }
            }

            bests.Add(blueprint, bestProcess);
            Console.WriteLine($"Blueprint {blueprint.Number} DONE: New best with geodes {bestProcess.Geode}.");
        }

        var geodes = bests.Values.Select(v => v.Geode).ToArray();
        foreach (var best in bests)
        {
            Console.WriteLine($"Blueprint {best.Key.Number}: Geodes {best.Value.Geode}");
        }

        return geodes[0] * geodes[1] * geodes[2];
    }

    private static int Part1(string input)
    {
        var blueprints = input.Split(Environment.NewLine).Select(Blueprint.Parse);
        var bests = new Dictionary<Blueprint, Process>();

        foreach (var blueprint in blueprints)
        {
            var pb = new Stack<Tuple<Process, RobotType?>>();
            pb.Push(new Tuple<Process, RobotType?>(new Process(blueprint), null));

            Process bestProcess = null;
            while (pb.Count > 0)
            {
                var next = pb.Pop();
                var p = next.Item1;
                RobotType? toBuild = next.Item2;
                while (p.Minute < p.Minutes)
                {
                    p.Tick(toBuild);
                    if (p.Minute == p.Minutes) break;

                    var buildTypes = p.CanBuild();
                    toBuild = null;
                    if (buildTypes.Count == 0) continue;

                    if (buildTypes.Count == 1)
                    {
                        pb.Push(new Tuple<Process, RobotType?>(p.Copy(), buildTypes[0]));
                    }
                    else
                    {
                        // Add first choice and add copy to the stack
                        foreach (var robotType in buildTypes)
                        {
                            pb.Push(new Tuple<Process, RobotType?>(p.Copy(), robotType));
                        }
                    }
                }

                if (bestProcess == null || p.Geode > bestProcess.Geode)
                {
                    bestProcess = p;

                    Console.WriteLine($"Blueprint {blueprint.Number}: New best with geodes {p.Geode}. In Stack {pb.Count}");
                }
            }

            bests.Add(blueprint, bestProcess);
            Console.WriteLine($"Blueprint {blueprint.Number} DONE: New best with geodes {bestProcess.Geode}.");
        }

        var result = 0;
        foreach (var best in bests)
        {
            Console.WriteLine($"Blueprint {best.Key.Number}: Geodes {best.Value.Geode}");
            result += best.Key.Number * best.Value.Geode;
        }

        return result;
    }
}

public record Process(Blueprint Blueprint, int Minutes = 24)
{
    public int Ore { get; private set; } = 0;
    public int Clay { get; private set; }  = 0;
    public int Obsidian { get; private set; }  = 0;
    public int Geode { get; private set; }  = 0;
    public int Minute { get; private set; }  = 0;

    public int OreRobots { get; private set; }  = 1;
    public int ClayRobots { get; private set; }  = 0;
    public int ObsidianRobots { get; private set; }  = 0;
    public int GeodeRobots { get; private set; }  = 0;

    public List<RobotType> CanBuild()
    {
        var result = new List<RobotType>();
        if(Ore >= Blueprint.GeodeOreCost && Obsidian >= Blueprint.GeodeObsCost ) result.Add(RobotType.Geode);
        if(Ore >= Blueprint.ObsOreCost && Clay >= Blueprint.ObsClayCost && Obsidian <= Blueprint.GeodeObsCost) result.Add(RobotType.Obsidian);
        if(Ore >= Blueprint.ClayCost && Clay <= Blueprint.ObsClayCost ) result.Add(RobotType.Clay);
        if(Ore >= Blueprint.OreCost && (Ore <= Blueprint.ObsOreCost || Ore <= Blueprint.GeodeOreCost || Ore <= Blueprint.ClayCost)) result.Add(RobotType.Ore);
        return result;
    }

    public void Tick(RobotType? toBuild)
    {
        //Spending
        //Ore to clay ratio

        //Dont check build possibility, assume correct.
        switch (toBuild)
        {
            case RobotType.Ore: Ore -= Blueprint.OreCost; break;
            case RobotType.Clay: Ore -= Blueprint.ClayCost; break;
            case RobotType.Obsidian: Ore -= Blueprint.ObsOreCost;
                Clay -= Blueprint.ObsClayCost; break;
            case RobotType.Geode: Ore -= Blueprint.GeodeOreCost; Obsidian -= Blueprint.GeodeObsCost; break;
        }

        //Mining
        Ore += OreRobots;
        Clay += ClayRobots;
        Obsidian += ObsidianRobots;
        Geode += GeodeRobots;
        
        // Build
        switch (toBuild)
        {
            case RobotType.Ore: OreRobots++; break;
            case RobotType.Clay: ClayRobots++; break;
            case RobotType.Obsidian: ObsidianRobots++; break;
            case RobotType.Geode: GeodeRobots++; break;
        }
        
        //Console.WriteLine($"{Minute + 1}: Built {robotTypeBuilding}; Ore: {OreRobots}|{Ore}; Clay: {ClayRobots}|{Clay}|{Blueprint.OreClay:0.00}|{oreClay:0.00}; Obsidian: {ObsidianRobots}|{Obsidian}|{Blueprint.OreObsidian:0.00}|{oreObsidian:0.00}; Geode: {GeodeRobots}|{Geode}");

        Minute++;
    }


    public Process Copy()
    {
        return new Process(this)
        {
            Ore = Ore,
            Clay = Clay,
            Obsidian = Obsidian,
            Geode = Geode,
            OreRobots = OreRobots,
            ClayRobots = ClayRobots,
            ObsidianRobots = ObsidianRobots,
            GeodeRobots = GeodeRobots,
            Minute = Minute
        };
    }
}

public enum RobotType
{
    Ore,
    Clay,
    Obsidian,
    Geode
}

public record Blueprint(int Number, int OreCost, int ClayCost, int ObsOreCost, int ObsClayCost, int GeodeOreCost, int GeodeObsCost)
{
    private static Regex parsex = new Regex(
        @"Blueprint (?<number>\d+): Each ore robot costs (?<oreCost>\d+) ore. Each clay robot costs (?<clayCost>\d+) ore. Each obsidian robot costs (?<obsOreCost>\d+) ore and (?<obsClayCost>\d+) clay. Each geode robot costs (?<geodeOreCost>\d+) ore and (?<geodeObsCost>\d+) obsidian.");

    public float OreClay = ObsClayCost / (float)(ObsOreCost + GeodeOreCost);
    public float OreObsidian = GeodeObsCost / (float)(ObsOreCost + GeodeOreCost);
    /*
     * 

ore 5
caly 14
obs 7

2 : 6 : 3


     */
    public static Blueprint Parse(string arg)
    {
        var m = parsex.Match(arg);
        return new Blueprint(
            int.Parse(m.Groups["number"].Value),
            int.Parse(m.Groups["oreCost"].Value),
            int.Parse(m.Groups["clayCost"].Value),
            int.Parse(m.Groups["obsOreCost"].Value),
            int.Parse(m.Groups["obsClayCost"].Value),
            int.Parse(m.Groups["geodeOreCost"].Value),
            int.Parse(m.Groups["geodeObsCost"].Value)
        );
    }
}