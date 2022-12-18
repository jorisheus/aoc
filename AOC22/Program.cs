// See https://aka.ms/new-console-template for more information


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
};


Console.WriteLine("Hello, World!");
Console.WriteLine("This is advent of code 2022...");

for (var i = 15; i < helpers.Count; i++)
{
    var path = $"input-{i + 1}.txt";
    if (!File.Exists(path)) continue;

    var input = File.ReadAllText(path);
    var output = helpers[i].SolvePuzzle(input);
    
    Console.WriteLine($"Output for day {i+1}: {output}");
    
    File.WriteAllText($"output-{i+1}.txt", output);
}

Console.ReadKey();