using Xunit;

namespace AOC22.Test;

public class HelperDay6Tests
{
    [Theory]
    [InlineData("aaab")]
    [InlineData("aaba")]
    [InlineData("abaa")]
    [InlineData("baaa")]
    [InlineData("baab")]
    [InlineData("abba")]
    [InlineData("baba")]
    public void WhenSomeCharsEqual_ReturnsTrue(string input)
    {
        Assert.True(HelperDay6.EqualsOthers(input));
    }
    
    [Theory]
    [InlineData("abcd")]
    [InlineData("aBcD")]
    public void WhenAllCharsDiffer_ReturnsTrue(string input)
    {
        Assert.False(HelperDay6.EqualsOthers(input));
    }
    
    [Theory]
    [InlineData("bvwbjplbgvbhsrlpgdmjqwftvncz", 5)]
    [InlineData("nppdvjthqldpwncqszvftbrmjlhg", 6)]
    [InlineData("nznrnfrfntjfmvfwmzdfjlvtqnbhcprsg", 10)]
    [InlineData("zcfzfwzzqfrljwzlrfnpqdbhtmscgvjw", 11)]
    public void GivenInput_With4chars_ShouldGiveExpectedResult(string input, int expectedResult)
    {
        var subject = new HelperDay6();
        Assert.Equal(expectedResult, subject.GetUniquePacketIndex(input, 4));
    }
    
    [Theory]
    [InlineData("mjqjpqmgbljsphdztnvjfqwrcgsmlb", 19)]
    [InlineData("bvwbjplbgvbhsrlpgdmjqwftvncz", 23)]
    [InlineData("nppdvjthqldpwncqszvftbrmjlhg", 23)]
    [InlineData("nznrnfrfntjfmvfwmzdfjlvtqnbhcprsg", 29)]
    public void GivenInput_With14Chars_ShouldGiveExpectedResult(string input, int expectedResult)
    {
        var subject = new HelperDay6();
        Assert.Equal(expectedResult, subject.GetUniquePacketIndex(input, 14));
    }
}