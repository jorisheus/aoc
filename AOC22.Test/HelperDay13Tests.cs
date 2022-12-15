using Xunit;

namespace AOC22.Test;

public class HelperDay13Tests
{
    
    [Theory]
    [InlineData("[1,1,3,1,1]", "[1,1,5,1,1]")]
    [InlineData("[[1],[2,3,4]]", "[[1],4]")]
    [InlineData("[[4,4],4,4]", "[[4,4],4,4,4]")]
    [InlineData("[]", "[3]")]
    public void GivenLowerArray_IsLower(string array1, string array2)
    {
        var a1 = HelperDay13.Element.FromString(array1).Item1 as HelperDay13.ArrayElement;
        var a2 = HelperDay13.Element.FromString(array2).Item1 as HelperDay13.ArrayElement;
        
        Assert.True(a1.LessThan(a2));

    }
    [Theory]
    [InlineData("[9]", "[[8,7,6]]")]
    [InlineData("[7,7,7,7]", "[7,7,7]")]
    [InlineData("[[[]]]", "[[]]")]
    [InlineData("[1,[2,[3,[4,[5,6,7]]]],8,9]", "[1,[2,[3,[4,[5,6,0]]]],8,9]")]
    public void GivenHigherArray_IsHigher(string array1, string array2)
    {
        var a1 = HelperDay13.Element.FromString(array1).Item1 as HelperDay13.ArrayElement;
        var a2 = HelperDay13.Element.FromString(array2).Item1 as HelperDay13.ArrayElement;
        
        Assert.False(a1.LessThan(a2));

    }


}