using System.Text.RegularExpressions;

public class HelperDay6 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        return 
            GetUniquePacketIndex(input, 4) + Environment.NewLine + GetUniquePacketIndex(input, 14);
    }
    public int GetUniquePacketIndex(string input, int length)
    {
        for (int i = length; i < input.Length; i++)
        {
            var packet = input.Substring(i - length, length);
            
            if (!EqualsOthers(packet))
            {
                Console.WriteLine($"Found start of packet at: {i} which is {packet} ");
                return i;
            }
        }

        return -1;
    }

    public static bool EqualsOthers(string compare)
    {
        if (compare.Length < 2) return false;
        for(int i=1; i< compare.Length; i++)
            if (compare[0] == compare[i])
                return true;

        return EqualsOthers(compare.Substring(1));
    }
}