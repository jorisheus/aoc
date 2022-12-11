using Xunit;

namespace AOC22.Test;

public class HelperDay11Tests
{
    
    [Fact]
    public void GivenPlusOperator_ReturnCorrectActionItem()
    {
        var subject = new HelperDay11.Monkey(new ulong[]{10, 11, 13, 14}, "+", 2, 5, 1, 0);

        var actions = subject.InspectItems();
        
        Assert.Collection(actions, 
            i => { Assert.Equal(4, (int)i.Item); Assert.Equal(0, i.Monkey); },
            i=> { Assert.Equal(4, (int)i.Item); Assert.Equal(0, i.Monkey); },
            i => { Assert.Equal(5, (int)i.Item); Assert.Equal(1, i.Monkey); },
            i => { Assert.Equal(5, (int)i.Item); Assert.Equal(1, i.Monkey); });
        
        Assert.Equal(4, subject.InspectedItems);
        Assert.Empty(subject.Items);

    }


}