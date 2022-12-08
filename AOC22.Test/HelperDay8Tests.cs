using Xunit;

namespace AOC22.Test;

public class HelperDay8Tests
{
    private readonly string[] _lines = new[]
    {
        "$ cd /",
        "$ ls",
        "dir a",
        "14848514 b.txt",
        "8504156 c.dat",
        "dir d",
        "$ cd a",
        "$ ls",
        "dir e",
        "29116 f",
        "2557 g",
        "62596 h.lst",
        "$ cd e",
        "$ ls",
        "584 i",
        "$ cd ..",
        "$ cd ..",
        "$ cd d",
        "$ ls",
        "4060174 j",
        "8033020 d.log",
        "5626152 d.ext",
        "7214296 k"
    };
    
    /*
    [Theory]
    [InlineData("e", 584)]
    [InlineData("a", 94853)]
    [InlineData("d", 24933642)]
    public void GivenInput_With14Chars_ShouldGiveExpectedResult(string input, int expectedResult)
    {
        var subject = new HelperDay6();
        Assert.Equal(expectedResult, subject.GetUniquePacketIndex(input, 14));
    }*/

    [Fact]
    public void GivenInput_DirsUnder10000_Shouldbe()
    {
        var subject = new HelperDay7();
        var structure = subject.BuildStructure(_lines);
        
        Assert.Equal(95437, subject.TotalOfDirsUnder(structure, 100000));

    }

    [Fact]
    public void GivenInput_DirsToRemove()
    {
        var subject = new HelperDay7();
        var structure = subject.BuildStructure(_lines);
        
        Assert.Equal(24933642, subject.DirectoryToRemove(structure, 70000000, 30000000).Size);

    }
}