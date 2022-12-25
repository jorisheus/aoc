using System.Text.RegularExpressions;

namespace AOC22;

public class HelperDay21 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var monkeys = input.Split(Environment.NewLine).Select(Monkey.Parse).ToDictionary(m => m.Name, m=>m);

        foreach (var opsMonkey in monkeys.Values.OfType<OpsMonkey>())
        {
            opsMonkey.BindMonkey(monkeys[opsMonkey.Part1], monkeys[opsMonkey.Part2]);
        }

        var root = monkeys["root"] as OpsMonkey;
        var hv = root.Monkey1.ContainsHuman ? 
            root.Monkey1.GetHumanValue(root.Monkey2.Result()):
            root.Monkey2.GetHumanValue(root.Monkey1.Result());
        
        

        return hv.ToString();
    }

    public abstract record Monkey(string Name)
    {
        private static readonly Regex parsex =
            new(@"(?<name>[a-z]+): ((?<num>\d+)|(?<p1>[a-z]+) (?<op>[+-/*]) (?<p2>[a-z]+))");
        public static Monkey Parse(string input)
        {
            //drzm: hmdt - zczc
            var match = parsex.Match(input);

            if (match.Groups["name"].Value == "humn")
                return new ManMonkey("humn");
            
            if (match.Groups["num"].Success)
                return new NumberMonkey(Name: match.Groups["name"].Value, Number: int.Parse(match.Groups["num"].Value));
            
            return new OpsMonkey(Name: match.Groups["name"].Value, 
                Operator: match.Groups["op"].Value[0],
                Part1: match.Groups["p1"].Value,
                Part2: match.Groups["p2"].Value
                );
        }

        public abstract long Result();
        public abstract bool ContainsHuman { get; }

        public abstract long GetHumanValue(long shouldEqual);
    }

    public record NumberMonkey(string Name, int Number) : Monkey(Name)
    {
        public override long Result() => Number;
        public override bool ContainsHuman => false;
        public override long GetHumanValue(long shouldEqual) => 0;
    }
    
    public record ManMonkey(string Name) : Monkey(Name)
    {
        public override long Result() => 0;
        public override bool ContainsHuman => true;
        public override long GetHumanValue(long shouldEqual) => shouldEqual;
    }

    public record OpsMonkey(string Name, char Operator, string Part1, string Part2) : Monkey(Name)
    {
        public void BindMonkey(Monkey monkey1, Monkey monkey2)
        {
            Monkey1 = monkey1;
            Monkey2 = monkey2;
        }

        public Monkey Monkey2 { get; set; }

        public Monkey Monkey1 { get; set; }

        public override long Result() => Operator switch
        {
            '+' => Monkey1.Result() + Monkey2.Result(),
            '-' => Monkey1.Result() - Monkey2.Result(),
            '*' => Monkey1.Result() * Monkey2.Result(),
            '/' => Monkey1.Result() / Monkey2.Result(),
            _ => throw new NotImplementedException()
        };

        public override bool ContainsHuman => Monkey1.ContainsHuman || Monkey2.ContainsHuman;

        public override long GetHumanValue(long shouldEqual)
        {
            if (!ContainsHuman) throw new Exception("Cant calculate here");
            if (Monkey1.ContainsHuman)
            {
                var value = ResultBackwardForMonkey1(shouldEqual);
                return Monkey1.GetHumanValue(value);
            }
            else
            {
                var value = ResultBackwardForMonkey2(shouldEqual);
                return Monkey2.GetHumanValue(value);
            }
        }
        
        private long ResultBackwardForMonkey1(long shouldEqual) => Operator switch
        {
            '+' => shouldEqual - Monkey2.Result(),
            '-' => shouldEqual + Monkey2.Result(),
            '*' => shouldEqual / Monkey2.Result(), //X = A * B -> A = X / B
            '/' => shouldEqual * Monkey2.Result(),
            _ => throw new NotImplementedException()
        };
        
        private long ResultBackwardForMonkey2(long shouldEqual) => Operator switch
        {
            '+' => shouldEqual - Monkey1.Result(),
            '-' => Monkey1.Result() - shouldEqual, // X = A - B -> B = A - X
            '*' => shouldEqual / Monkey1.Result(), //X = A * B -> B = X / A
            '/' => Monkey1.Result() / shouldEqual, // X = A / B -> B = A / X
            _ => throw new NotImplementedException()
        };
    };

}
