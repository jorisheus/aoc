public class HelperDay10 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var instructions = Read(input.Split(Environment.NewLine));

        var result = Process(instructions);
        var strength = GetSignalStrength(result);

        var sum = strength[20] + strength[60] + strength[100] + strength[140] + strength[180] + strength[220];

        instructions = Read(input.Split(Environment.NewLine));
        var image = GenerateImage(instructions);
        
        return sum + Environment.NewLine + string.Join(Environment.NewLine, image);
    }

    public List<Instruction> Read(string[] input)
    {
        var result = new List<Instruction>();
        foreach (var s in input)
        {
            var instruction = s.Remove(4);
            if(instruction == "addx")
                result.Add(new Instruction(instruction, int.Parse(s.Substring(5))));
            else
                result.Add(new Instruction(instruction, 0));
        }

        return result;
    }

    public int[] Process(List<Instruction> instructions)
    {
        var result = new List<int>();
        var x = 1;
        var cycle = 1;
        var instruction = 0;
        var currentInstruction = instructions[instruction];
        
        // Before the first cycle
        result.Add(x);
        while (true)
        {
            x = currentInstruction.Execute(x);
            cycle++;
            
            result.Add(x);
            
            if (currentInstruction.Executions == currentInstruction.Cycles)
            {
                instruction++;
                if (instruction >= instructions.Count) break;
                currentInstruction = instructions[instruction];
            }
        }

        return result.ToArray();
    }
    
    public List<string> GenerateImage(List<Instruction> instructions)
    {
        var result = new List<string>();
        var x = 1;
        var cycle = 1;
        var instruction = 0;
        var currentInstruction = instructions[instruction];
        var currentLine = "";
        
        // Before the first cycle
        for(int i = 0; i < 240; i++)
        {
            var nextX = currentInstruction.Execute(x);
            cycle++;

            currentLine += (i % 40) >= x - 1 && (i % 40) <= x + 1 ? '█': ' ';
            
            if (currentInstruction.Executions == currentInstruction.Cycles)
            {
                instruction++;
                if (instruction >= instructions.Count) break;
                currentInstruction = instructions[instruction];
            }

            if (i % 40 == 39 && i > 0)
            {
                result.Add(currentLine);
                currentLine = "";
            }

            x = nextX;
        }
        
        result.Add(currentLine);

        return result;
    }
    
    public int[] GetSignalStrength(int[] input)
    {
        var result = new List<int>();

        for (int i = 0; i < input.Length; i++)
        {
            result.Add(input[i] * i);
        }

        return result.ToArray();
    }

    public record Instruction(string Type, int Amount)
    { 
        public int Executions { get; private set; } = 0;
        public int Execute(int x)
        {
            Executions++;
            if (Type == "noop") return x;
            if (Executions == 2)
                return x + Amount;

            return x;
        }
        
        public int Cycles => Type == "noop" ? 1 : 2;
    }
}