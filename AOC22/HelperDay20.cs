namespace AOC22;

public class HelperDay20 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var original = input.Split(Environment.NewLine).Select(int.Parse).ToArray();
        var result = original.ToList();
        
        Console.WriteLine(string.Join(" ", result.Select(r => r.ToString(" 00;-00"))));

        for (int i = 0; i < original.Length; i++)
        {
            var toMove = original[i];
            if(toMove == 0) continue;
            
            var origPos = result.IndexOf(toMove);
            
            result.RemoveAt(origPos);
            
            var newPos = origPos + toMove;
            if (newPos > 0)
                newPos = (newPos % result.Count);
            else
                newPos = result.Count + (newPos % result.Count);
            
            result.Insert(newPos, toMove);
            
            //Console.WriteLine($"{toMove}: {origPos} -> {newPos}");
            //Console.WriteLine(string.Join(" ", result.Select(r => r.ToString(" 00;-00"))));
        }

        var zeroPos = result.IndexOf(0);
        var pos1000 = ((1000 % original.Length) + zeroPos) % original.Length;
        var pos2000 = ((2000 % original.Length) + zeroPos) % original.Length;
        var pos3000 = ((3000 % original.Length) + zeroPos) % original.Length;

        return (result[pos1000] + result[pos2000] + result[pos3000]).ToString();
    }
}