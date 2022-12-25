// See https://aka.ms/new-console-template for more information


using AOC22;

var helpers = new List<ILittleHelper>
{
    new HelperDay1(),
    new HelperDay2(),
    new HelperDay3(),
    new HelperDay4(),
    new HelperDay5(),
    new HelperDay6(),
    new HelperDay7(),
    new HelperDay8(),
    new HelperDay9(),
    new HelperDay10(),
    new HelperDay11(),
    new HelperDay12(),
    new HelperDay13(),
    new HelperDay14(),
    new HelperDay15(),
    new HelperDay16(),
    new HelperDay17(),
    new HelperDay18(),
    new HelperDay19(),
    new HelperDay20(),
    new HelperDay21(),
};


Console.WriteLine("Hello, World!");
Console.WriteLine("This is advent of code 2022...");

var day = 19;

var path = $"input-{day}.txt";

var input = File.ReadAllText(path);
var output = helpers[day-1].SolvePuzzle(input);

Console.WriteLine($"Output for day {day}: {output}");

File.WriteAllText($"output-{day}.txt", output);

Console.ReadKey();