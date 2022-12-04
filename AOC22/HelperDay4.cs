public class HelperDay4 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var pairs = lines.Select(l => Pair.FromString(l)).ToList();

        var count = pairs.Count(p => p.ContainsEachOther());
        var count2 = pairs.Count(p => p.Overlaps());
        
        return count.ToString() + Environment.NewLine + count2.ToString();
    }

    public record Pair(Range One, Range Two)
    {
        public static Pair FromString(string line)
        {
            var parts = line.Split(",");
            return new Pair(Range.FromString(parts[0]), Range.FromString(parts[1]));
        }

        public bool ContainsEachOther()
        {
            return One.Contains(Two) || Two.Contains(One);
        }
        public bool Overlaps()
        {
            return One.Overlaps(Two);// || Two.Overlaps(One);
        }
    }

    public record Range(int Lower, int Upper)
    {
        public static Range FromString(string range)
        {
            var parts = range.Split('-');
            return new Range(int.Parse(parts[0]), int.Parse(parts[1]));
        }

        public bool Contains(Range b)
        {
            return Lower <= b.Lower && Upper >= b.Upper;
        }
        
        //5-7,7-9 !
        //2-8,3-7 !
        //6-6,4-6 !
        //2-6,4-8 !
        //1-4,5-8 X
        //8-10,1-2 X
        public bool Overlaps(Range b)
        {
            var r1 = Enumerable.Range(Lower, Upper + 1 - Lower);
            var r2 = Enumerable.Range(b.Lower, b.Upper + 1 - b.Lower);
            return r1.Any(i => r2.Contains(i));
        }
    }
}