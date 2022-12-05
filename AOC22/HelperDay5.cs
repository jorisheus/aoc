using System.Text.RegularExpressions;

public class HelperDay5 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var stacks = ReadStacks(lines.Take(9).ToArray());
        var stacks2 = ReadStacks(lines.Take(9).ToArray());

        var actions = lines.Skip(10).Select(Action.FromLine);

        foreach (var action in actions)
        {
            var from = stacks[action.From - 1];
            var to = stacks[action.To - 1];
            action.Move(from, to);
        }
        
        foreach (var action in actions)
        {
            var from = stacks2[action.From - 1];
            var to = stacks2[action.To - 1];
            action.MoveAsWhole(from, to);
        }

        return 
            new string(stacks.Select(s => s.Peek()).ToArray())
            + Environment.NewLine +
            new string(stacks2.Select(s => s.Peek()).ToArray());
    }

    private List<Stack<char>> ReadStacks(string[] lines)
    {
        List<Stack<char>> stacks = new List<Stack<char>>(9);
        for(int i=0; i<9;i++) stacks.Add(new Stack<char>());
        for (int i = lines.Length - 2; i > -1; i--)
        {
            var l = lines[i];
            for (int s = 0; s < 9; s++)
            {
                var crate = l[s * 4 + 1];
                if(crate != ' ')
                    stacks[s].Push(crate);
            }
        }

        return stacks;
    }

    public record Action(int Amount, int From, int To)
    {
        private static Regex instruction = new Regex(@"move ([0-9]+) from ([0-9]+) to ([0-9]+)");

        public void Move(Stack<char> from, Stack<char> to)
        {
            for (int i = 0; i < Amount; i++)
            {
                to.Push(from.Pop());
            }
        }
        
        public void MoveAsWhole(Stack<char> from, Stack<char> to)
        {
            var tmp = new Stack<char>();
            for (int i = 0; i < Amount; i++)
            {
                tmp.Push(from.Pop());
            }
            for (int i = 0; i < Amount; i++)
            {
                to.Push(tmp.Pop());
            }
        }
        
        public static Action FromLine(string line)
        {
            var match = instruction.Match(line);
            return new Action(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value),
                int.Parse(match.Groups[3].Value));
        }
    }
}