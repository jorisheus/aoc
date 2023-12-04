using System.Text.RegularExpressions;

namespace AOC23;

public enum Color
{
    red,
    green,
    blue
}

public record Part(int Value, Color Color);

public class HelperDay2 : ILittleHelper
{
    private static readonly Regex reg = new Regex("Game (?<game>\\d+): (?<sets>((\\d+ (blue|green|red)(, |; )?)+)+)");
    private static readonly Regex regSet = new Regex("(?<value>\\d+) (?<color>blue|green|red)");

    public string SolvePuzzle(string input)
    {
        // Get all seperate lines in an array
        var lines = input.Split(Environment.NewLine);

        //Game 2: 1 blue, 2 green; 3 green, 4 blue, 1 red; 1 green, 1 blue

        long runningTOtal = 0;
        foreach (var line in lines)
        {
            var parts = reg.Match(line);

            var game = parts.Groups["game"].Value;
            var setsString = parts.Groups["sets"].Value;
            var sets =
                setsString.Split(';')
                    .Select(s => s.Trim())
                    .Select(GetSet).ToList();


            if (
                sets.All(s =>
                    s.All(p => p is not {Key: Color.red}) ||
                    s.Where(p => p is {Key:Color.red})
                        .All(p => p is {Value: <= 12})) &&
                sets.All(s =>
                    s.All(p => p is not {Key: Color.green}) ||
                    s.Where(p => p is {Key:Color.green})
                        .All(p => p is {Value: <= 13})) &&
                sets.All(s =>
                    s.All(p => p is not {Key: Color.blue}) ||
                    s.Where(p => p is {Key:Color.blue})
                        .All(p => p is {Value: <= 14}))
            )
            {
                runningTOtal += long.Parse(game);
            }
        }

        return runningTOtal.ToString();
    }

    private static Dictionary<Color, int> GetSet(string set)
    {
        var setParts = set.Split(',').Select(s => s.Trim());
        return setParts.Select(p => GetPart(p)).ToDictionary(p => p.color, p => p.value);
    }

    private static (int value, Color color) GetPart(string part)
    {
        var partList = regSet.Match(part);
        return (int.Parse(partList.Groups["value"].Value), Enum.Parse<Color>(partList.Groups["color"].Value));
    }

    public string SolvePuzzle2(string input)
    {
        // Get all seperate lines in an array
        var lines = input.Split(Environment.NewLine);

        //Game 2: 1 blue, 2 green; 3 green, 4 blue, 1 red; 1 green, 1 blue

        long runningTOtal = 0;
        foreach (var line in lines)
        {
            var parts = reg.Match(line);

            var game = parts.Groups["game"].Value;
            var setsString = parts.Groups["sets"].Value;
            var sets =
                setsString.Split(';')
                    .Select(s => s.Trim())
                    .Select(GetSet).ToList();

            int redMin = 0;
            int greenMin = 0;
            int blueMin = 0;

            foreach (var set in sets)
            {
                if(set.ContainsKey(Color.red))
                    redMin = Math.Max(redMin, set.First(s => s.Key == Color.red).Value);
                if(set.ContainsKey(Color.green))
                    greenMin = Math.Max(greenMin, set.First(s => s.Key == Color.green).Value);
                if(set.ContainsKey(Color.blue))
                    blueMin = Math.Max(blueMin, set.First(s => s.Key == Color.blue).Value);
            }

            runningTOtal += redMin * greenMin * blueMin;

        }

        return runningTOtal.ToString();
    }
}