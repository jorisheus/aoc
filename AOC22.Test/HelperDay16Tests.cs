using Xunit;

namespace AOC22.Test;

public class HelperDay16Tests
{
    
    [Fact]
    public void GivenOneValveOpened_Returns29minsOfFlow()
    {
        var subject = new Path(30);
        subject.AddAction(ActionType.Open, new Valve("Valve BB has flow rate=13; tunnels lead to valves CC, AA"));
        Assert.Equal(13 * 29, subject.Value);

    }
    
    [Fact]
    public void GivenThreeValves_ChoosesOptimalPath()
    {
        var valves = HelperDay16.Initialize(new[]
        {
            "Valve AA has flow rate=1; tunnels lead to valves BB, CC",
            "Valve BB has flow rate=2; tunnels lead to valves AA",
            "Valve CC has flow rate=3; tunnels lead to valves BB"
        });

        var subject = new PipeSystem(valves);
        
        var result = subject.FindBestOne();
        Assert.Equal(3* 28 + 2 * 26 + 1 * 24, result?.Value);
        Assert.Equal("CCCCBBBBAAAA", result?.PathString);
    }
    
    [Fact]
    public void GivenThreeValves_WithAllConnected_ChoosesOptimalPath()
    {
        var valves = HelperDay16.Initialize(new[]
        {
            "Valve AA has flow rate=1; tunnels lead to valves BB, CC",
            "Valve BB has flow rate=2; tunnels lead to valves AA, CC",
            "Valve CC has flow rate=3; tunnels lead to valves BB, AA"
        });

        var subject = new PipeSystem(valves);
        
        var result = subject.FindBestOne();
        Assert.Equal(3* 28 + 2 * 26 + 1 * 24, result?.Value);
        Assert.Equal("CCCCBBBBAAAA", result?.PathString);
    }
    
    [Fact]
    public void GivenExampleInput_ChoosesOptimalPath()
    {
        var valves = HelperDay16.Initialize(new[]
        {
            "Valve AA has flow rate=0; tunnels lead to valves DD, II, BB",
            "Valve BB has flow rate=13; tunnels lead to valves CC, AA",
            "Valve CC has flow rate=2; tunnels lead to valves DD, BB",
            "Valve DD has flow rate=20; tunnels lead to valves CC, AA, EE",
            "Valve EE has flow rate=3; tunnels lead to valves FF, DD",
            "Valve FF has flow rate=0; tunnels lead to valves EE, GG",
            "Valve GG has flow rate=0; tunnels lead to valves FF, HH",
            "Valve HH has flow rate=22; tunnel leads to valve GG",
            "Valve II has flow rate=0; tunnels lead to valves AA, JJ",
            "Valve JJ has flow rate=21; tunnel leads to valve II"
        });

        var subject = new PipeSystem(valves);
        
        //var result = subject.FindBestPath(new []{valves[3], valves[1], valves[9], valves[7], valves[4], valves[2]});
        var result = subject.FindBestOne();
        Assert.Equal(1651, result?.Value);
        Assert.Equal("DDDDCCBBBBAAIIJJJJIIAADDEEFFGGHHHHGGFFEEEEDDCCCC", result?.PathString);
    }
    
    [Fact]
    public void GivenExampleInput_WithElephant_ChoosesOptimalPath()
    {
        var valves = HelperDay16.Initialize(new[]
        {
            "Valve AA has flow rate=0; tunnels lead to valves DD, II, BB",
            "Valve BB has flow rate=13; tunnels lead to valves CC, AA",
            "Valve CC has flow rate=2; tunnels lead to valves DD, BB",
            "Valve DD has flow rate=20; tunnels lead to valves CC, AA, EE",
            "Valve EE has flow rate=3; tunnels lead to valves FF, DD",
            "Valve FF has flow rate=0; tunnels lead to valves EE, GG",
            "Valve GG has flow rate=0; tunnels lead to valves FF, HH",
            "Valve HH has flow rate=22; tunnel leads to valve GG",
            "Valve II has flow rate=0; tunnels lead to valves AA, JJ",
            "Valve JJ has flow rate=21; tunnel leads to valve II"
        });

        var subject = new PipeSystemTwoVisitors(valves, 26);
        
        //var result = subject.FindBestPath(new []{valves[3], valves[1], valves[9], valves[7], valves[4], valves[2]});
        var result = subject.FindBestOne();
        Assert.Equal(1707, result?.Value);
        //Assert.Equal("DDDDCCBBBBAAIIJJJJIIAADDEEFFGGHHHHGGFFEEEEDDCCCC", result?.PathString);
    }


}