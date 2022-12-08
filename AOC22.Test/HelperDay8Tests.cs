using Xunit;

namespace AOC22.Test;

public class HelperDay8Tests
{
    private readonly string[] _lines = new[]
    {
        "30373",
        "25512",
        "65332",
        "33549",
        "35390"
    };
    
    
    [Fact]
    public void GivenInput_VisibleTrees()
    {
        var subject = new HelperDay8();
        var grid = subject.ReadGrid(_lines);
        
        Assert.Equal(21, subject.GetVisibilityCount(grid));

    }

    [Fact]
    public void GivenInput_HighestDistance()
    {
        var subject = new HelperDay8();
        var grid = subject.ReadGrid(_lines);
        
        Assert.Equal(8, subject.GetHighestDistanceScore(grid));

    }
    
    [Fact]
    public void GivenInput_PosGives()
    {
        var subject = new HelperDay8();
        var grid = subject.ReadGrid(_lines);
        
        Assert.Equal(4, subject.GetDistanceScore(grid, 2, 1));

    }
}