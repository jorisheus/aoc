// See https://aka.ms/new-console-template for more information


var helpers = new List<ILittleHelper>
{
    new HelperDay1(),
};


Console.WriteLine("Hello, World!");
Console.WriteLine("This is advent of code 2022...");

var day = 1;

var path = $"input-{day}.txt";
var pathTest = $"input-{day}-test.txt";
try
{

    var inputTest = File.ReadAllText(pathTest);
    //var outputTest = helpers[day-1].SolvePuzzle(inputTest);
    var output2Test = helpers[day-1].SolvePuzzle2(inputTest);

    //Console.WriteLine($"Output for day {day} TEST: {outputTest}");
    Console.WriteLine($"Output for day {day} Part 2 TEST: {output2Test}");
}
catch (Exception e)
{
    Console.WriteLine(e);
    throw;
}


var input = File.ReadAllText(path);
var output = helpers[day-1].SolvePuzzle(input);
var output2 = helpers[day-1].SolvePuzzle2(input);

Console.WriteLine($"Output for day {day}: {output}");
Console.WriteLine($"Output for day {day} Part 2: {output2}");

File.WriteAllText($"output-{day}.txt", output);

Console.ReadKey();