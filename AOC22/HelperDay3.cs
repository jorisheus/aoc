public class HelperDay3 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var packs = lines.Select(l => Backpack.FromRoundOne(l)).ToArray();

        var sum1 = packs.Sum(p => Backpack.CharToScore(p.GetSameContentItem()));

        var groups = new List<ElfGroup>();
        for (int i = 0; i < packs.Count(); i+=3)
        {
            groups.Add(ElfGroup.FromRoundTwo(new []{packs[i], packs[i+1], packs[i+2]}));
        }
        var sum2 = groups.Sum(p => Backpack.CharToScore(p.Badge));

        
        return sum1.ToString() + Environment.NewLine + sum2.ToString();
    }
}

public record ElfGroup
    (Backpack[] Packs, char Badge)
{

    public static ElfGroup FromRoundTwo(Backpack[] packs)
    {
        var sameItems = packs[0].DistinctItems();
        for (int i = 1; i < packs.Length; i++)
        {
            var di = packs[i].DistinctItems();
            sameItems = sameItems.Where(item => di.Contains(item)).ToArray();
        }

        return new ElfGroup(packs, sameItems.Single());
    }
}

public record Backpack
(string BagOne, string BagTwo)
{

    public char GetSameContentItem()
    {
        var items1 = BagOne.Distinct().OrderBy(c => c);
        var items2 = BagTwo.Distinct().OrderBy(c => c);

        return items1.FirstOrDefault(c => items2.Contains(c));
    }

    public char[] DistinctItems()
    {
        return BagOne.Distinct().Union(BagTwo.Distinct()).OrderBy(c => c).ToArray();
    }
    
    public static Backpack FromRoundOne(string contents)
    {
        return new Backpack(contents.Remove(contents.Length / 2), contents.Substring(contents.Length / 2));
    }

    public static int CharToScore(char c)
    {
        if (c >= 97)
            return c - 96;

        return c - 65 + 27;
    }
}