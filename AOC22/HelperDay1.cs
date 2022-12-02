public class HelperDay1 : ILittleHelper
{
    private readonly List<long> _elvesCalories = new();

    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);

        long runningTOtal = 0;
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                _elvesCalories.Add(runningTOtal);
                runningTOtal = 0;
                continue;
            }

            runningTOtal += long.Parse(line);
        }

        var firstAnswer = _elvesCalories.MaxBy(c => c).ToString();
        var secondAnswer = _elvesCalories.OrderByDescending(c => c).Take(3).Sum().ToString();
        return firstAnswer + Environment.NewLine + secondAnswer;
    }
}