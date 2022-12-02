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
            if (string.IsNullOrWhiteSpace(line))
            {
                // This means an empty line, that is the end of an Elf calorie list.
                // So, that means we can add the running total to a new elf
                _elvesCalories.Add(runningTOtal);
                runningTOtal = 0;
                continue;
            }

            // Add the calorie item to the running total and continue
            runningTOtal += long.Parse(line);
        }

        // Give the highest item in the list
        var firstAnswer = _elvesCalories.MaxBy(c => c).ToString();
        
        // Order from highest to lowest, take the first three items in the list and sum them together
        var secondAnswer = _elvesCalories.OrderByDescending(c => c).Take(3).Sum().ToString();
        return firstAnswer + Environment.NewLine + secondAnswer;
    }
}