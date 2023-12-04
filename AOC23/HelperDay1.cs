using AOC23;

public class HelperDay1 : ILittleHelper
{
    private readonly List<long> _elvesCalories = new();

    public string SolvePuzzle(string input)
    {
        // Get all seperate lines in an array
        var lines = input.Split(Environment.NewLine);

        long runningTOtal = 0;
        foreach (var line in lines)
        {
            var value = $"{line.First(char.IsDigit)}{line.Last(char.IsDigit)}";
            var number = long.Parse(value);
            

            // Add the calorie item to the running total and continue
            runningTOtal += number;
        }
        return runningTOtal.ToString();
    }

    public string SolvePuzzle2(string input)
    {
        // Get all seperate lines in an array
        
        var numbers = new Dictionary<string, int>
        {
            {"one", 1},
            {"two", 2},
            {"three", 3},
            {"four", 4},
            {"five", 5},
            {"six", 6},
            {"seven", 7},
            {"eight", 8},
            {"nine", 9},
        };
        
        var lines = input.Split(Environment.NewLine);

        long runningTOtal = 0;
        foreach (var line in lines)
        {
            var replaced = string.Empty;
            int firstNumber = -1;
            
            for(int pos = 0; pos < line.Length; pos++)
            {
                bool found = false;
                foreach (var n in numbers)
                {
                    if(line.Substring(pos).StartsWith(n.Key))
                    {
                        firstNumber = n.Value;
                        pos += n.Key.Length - 1;
                        found = true;
                        break;
                    }
                }
                if(!found && pos < line.Length)
                {
                    if(char.IsDigit(line[pos]))
                        firstNumber = int.Parse(line[pos].ToString());
                }
                if(firstNumber != -1)
                    break;
            }

            int lastNumber = -1;
            for(int pos = line.Length - 1; pos >= 0; pos--)
            {
                bool found = false;
                foreach (var n in numbers)
                {
                    if(line.Substring(pos).StartsWith(n.Key))
                    {
                        lastNumber = n.Value;
                        pos += n.Key.Length - 1;
                        found = true;
                        break;
                    }
                }
                if(!found && pos < line.Length)
                {
                    if(char.IsDigit(line[pos]))
                        lastNumber = int.Parse(line[pos].ToString());
                }
                if(lastNumber != -1)
                    break;
            }
            var value = $"{firstNumber}{lastNumber}";
            var number = long.Parse(value);
            runningTOtal += number;
        }
        return runningTOtal.ToString();
    }
}