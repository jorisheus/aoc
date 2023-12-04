// See https://aka.ms/new-console-template for more information


using AOC23;

var helpers = new List<ILittleHelper>
{
    new HelperDay1(),
    new HelperDay2(),
};


Console.WriteLine("Hello, World!");
Console.WriteLine("This is advent of code 2022...");

var day = 2;

var helper = helpers[day - 1];
var tests = new List<(string File, Func<string, string> Solver)>
{
    ($"input-{day}-1-test.txt", helper.SolvePuzzle),
    ($"input-{day}-2-test.txt", helper.SolvePuzzle2),
    ($"input-{day}.txt", helper.SolvePuzzle),
    ($"input-{day}.txt", helper.SolvePuzzle2),
};

foreach (var test in tests)
{
    try
    {
        if(!File.Exists(test.File)) continue;
        var input = File.ReadAllText(test.File);
        var output = test.Solver(input);
        Console.WriteLine($"Output for day {day} {test.File}: {output}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"Error occurred for day {day} {test.File}: {e.Message}");
    }
}

Console.ReadKey();