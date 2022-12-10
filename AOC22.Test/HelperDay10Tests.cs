using Xunit;

namespace AOC22.Test;

public class HelperDay10Tests
{
    private readonly string[] _lines = new[]
    {
        "noop",
        "addx 3",
        "addx -5"
    };
    
    private readonly string[] _lines2 = new[]
    {
        "addx 15",
        "addx -11",
        "addx 6",
        "addx -3",
        "addx 5",
        "addx -1",
        "addx -8",
        "addx 13",
        "addx 4",
        "noop",
        "addx -1",
        "addx 5",
        "addx -1",
        "addx 5",
        "addx -1",
        "addx 5",
        "addx -1",
        "addx 5",
        "addx -1",
        "addx -35",
        "addx 1",
        "addx 24",
        "addx -19",
        "addx 1",
        "addx 16",
        "addx -11",
        "noop",
        "noop",
        "addx 21",
        "addx -15",
        "noop",
        "noop",
        "addx -3",
        "addx 9",
        "addx 1",
        "addx -3",
        "addx 8",
        "addx 1",
        "addx 5",
        "noop",
        "noop",
        "noop",
        "noop",
        "noop",
        "addx -36",
        "noop",
        "addx 1",
        "addx 7",
        "noop",
        "noop",
        "noop",
        "addx 2",
        "addx 6",
        "noop",
        "noop",
        "noop",
        "noop",
        "noop",
        "addx 1",
        "noop",
        "noop",
        "addx 7",
        "addx 1",
        "noop",
        "addx -13",
        "addx 13",
        "addx 7",
        "noop",
        "addx 1",
        "addx -33",
        "noop",
        "noop",
        "noop",
        "addx 2",
        "noop",
        "noop",
        "noop",
        "addx 8",
        "noop",
        "addx -1",
        "addx 2",
        "addx 1",
        "noop",
        "addx 17",
        "addx -9",
        "addx 1",
        "addx 1",
        "addx -3",
        "addx 11",
        "noop",
        "noop",
        "addx 1",
        "noop",
        "addx 1",
        "noop",
        "noop",
        "addx -13",
        "addx -19",
        "addx 1",
        "addx 3",
        "addx 26",
        "addx -30",
        "addx 12",
        "addx -1",
        "addx 3",
        "addx 1",
        "noop",
        "noop",
        "noop",
        "addx -9",
        "addx 18",
        "addx 1",
        "addx 2",
        "noop",
        "noop",
        "addx 9",
        "noop",
        "noop",
        "noop",
        "addx -1",
        "addx 2",
        "addx -37",
        "addx 1",
        "addx 3",
        "noop",
        "addx 15",
        "addx -21",
        "addx 22",
        "addx -6",
        "addx 1",
        "noop",
        "addx 2",
        "addx 1",
        "noop",
        "addx -10",
        "noop",
        "noop",
        "addx 20",
        "addx 1",
        "addx 2",
        "addx 2",
        "addx -6",
        "addx -11",
        "noop",
        "noop",
        "noop"
    };
    
    
    [Fact]
    public void GivenInput_HasCorrectOutput()
    {
        var subject = new HelperDay10();
        var motions = subject.Read(_lines);
        var result = subject.Process(motions);
        
        Assert.Collection(result, 
            i => Assert.Equal(1, i),
            i=> Assert.Equal(1, i), 
            i => Assert.Equal(1, i),
            i => Assert.Equal(4, i),
            i => Assert.Equal(4, i),
            i => Assert.Equal(-1, i));

    }
    
    
    
    private readonly string[] _lines3 = new[]
    {
        "addx 2",
        "addx 1",
        "noop",
        "noop",
        "addx -10",
        "noop",
    };
    
    [Fact]
    public void GivenInput3_HasCorrectOutput()
    {
        var subject = new HelperDay10();
        var motions = subject.Read(_lines3);
        var result = subject.Process(motions);
        
        Assert.Collection(result, 
            i => 
                Assert.Equal(1, i),
            i=> Assert.Equal(1, i), 
            i => Assert.Equal(3, i),
            i => Assert.Equal(3, i),
            i => Assert.Equal(4, i),
            i => Assert.Equal(4, i),
            i => Assert.Equal(4, i),
            i => Assert.Equal(4, i),
            i => Assert.Equal(-6, i),
            i => Assert.Equal(-6, i));

    }
    
    [Fact]
    public void GivenInput2_HasCorrectOutput()
    {
        var subject = new HelperDay10();
        var motions = subject.Read(_lines2);
        var result = subject.Process(motions);
        var strength = subject.GetSignalStrength(result);
        
        Assert.Equal(21, result[20]);
        Assert.Equal(19, result[60]);
        Assert.Equal(18, result[100]);
        Assert.Equal(21, result[140]);
        Assert.Equal(16, result[180]);
        Assert.Equal(18, result[220]);
        
        Assert.Equal(420, strength[20]);
        Assert.Equal(1140, strength[60]);
        Assert.Equal(1800, strength[100]);
        Assert.Equal(2940, strength[140]);
        Assert.Equal(2880, strength[180]);
        Assert.Equal(3960, strength[220]);

        
        Assert.Equal(13140, strength[20] + strength[60] + strength[100] + strength[140] + strength[180] + strength[220]);
        
    }
    

}