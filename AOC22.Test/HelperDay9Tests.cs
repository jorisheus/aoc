using Xunit;

namespace AOC22.Test;

public class HelperDay9Tests
{
    private readonly string[] _lines = new[]
    {
        "R 4",
        "U 4",
        "L 3",
        "D 1",
        "R 4",
        "D 1",
        "L 5",
        "R 2",
    };
    private readonly string[] _lines2 = new[]
    {
        "R 5",
        "U 8",
        "L 8",
        "D 3",
        "R 17",
        "D 10",
        "L 25",
        "U 20",
    };
    
    
    [Fact]
    public void GivenInput_HasCorrectMoves()
    {
        var subject = new HelperDay9();
        var motions = subject.ReadMotions(_lines);
        var grid = new HelperDay9.Grid(1, false);
        foreach (var motion in motions)
        {
            grid.MoveHead(motion);
        }
        
        Assert.Equal(13, grid.History.Count);

    }
    [Fact]
    public void GivenInput2_HasCorrectMoves()
    {
        var subject = new HelperDay9();
        var motions = subject.ReadMotions(_lines2);
        var grid = new HelperDay9.Grid(9, false);
        foreach (var motion in motions)
        {
            grid.MoveHead(motion);
        }
        
        Assert.Equal(36, grid.History.Count);

    }

}