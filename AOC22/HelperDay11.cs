using System.Diagnostics;
using System.Text.RegularExpressions;

public class HelperDay11 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var monkeys = Read(input.Split(Environment.NewLine));

        for (int round = 0; round < 20; round++)
        {
            foreach (var monkey in monkeys)
            {
                var actions = monkey.InspectItems();
                foreach (var action in actions)
                {
                    monkeys[action.Monkey].Items.Enqueue(action.Item);
                }
            }

            Console.WriteLine($"###ROUND {round:00}####");
            var i = 1;
            foreach (var monkey in monkeys)
            {
                Console.WriteLine($"Monkey {i++}:\t{monkey.InspectedItems:00}\t {string.Join(", ", monkey.Items.ToArray())}");
            }
        }

        var monkeyBusiness = monkeys.OrderByDescending(m => m.InspectedItems).Select(m => m.InspectedItems).Take(2).Aggregate((a, b) => a*b);
        
        monkeys = Read(input.Split(Environment.NewLine));

        var superModulo = monkeys.Select(m => m.TestDivider).Aggregate((a, b) => a * b);

        for (int round = 0; round < 10000; round++)
        {
            foreach (var monkey in monkeys)
            {
                var actions = monkey.InspectItems(1, superModulo);
                foreach (var action in actions)
                {
                    monkeys[action.Monkey].Items.Enqueue(action.Item);
                }
            }

            if (round % 1000 == 999 || round == 0 || round == 19)
            {
                Console.WriteLine($"###ROUND {(round + 1):00}####");
                var i = 1;
                foreach (var monkey in monkeys)
                {
                    Console.WriteLine($"Monkey {i++}:\t{monkey.InspectedItems:00}\t {string.Join(", ", monkey.Items.ToArray())}");
                }
            }
        }

        var monkeyBusiness2 = monkeys.OrderByDescending(m => m.InspectedItems).Select(m => (ulong)m.InspectedItems).Take(2).Aggregate((a, b) => a*b);
        
        return monkeyBusiness + Environment.NewLine + monkeyBusiness2;
    }

    public List<Monkey> Read(string[] input)
    {
        var result = new List<Monkey>();
        for(int i = 0; i<= (input.Length / 7); i++)
        {
            var lines = input.Skip(i * 7).Take(7);
            result.Add(new Monkey(lines.ToArray()));
        }

        return result;
    }

    /*
Monkey 0:
  Starting items: 98, 89, 52
  Operation: new = old * 2
  Test: divisible by 5
    If true: throw to monkey 6
    If false: throw to monkey 1
     */

    public record ThrowAction(int Monkey, ulong Item);

    public class Monkey
    {
        public Queue<ulong> Items { get; }

        public Monkey(ulong[] items, string op, int operatorAmount, int testDivider, int trueAction, int falseAction)
        {
            Items = new Queue<ulong>(items);
            Operator = op;
            OperatorAmount = operatorAmount;
            TestDivider = testDivider;
            TrueAction = trueAction;
            FalseAction = falseAction;
        }

        public Monkey(string[] lines)
        {
            var startingItemsMatch = Regex.Match(lines[1], @"  Starting items: ((?<item>\d+)(, )?)+");
            Items = new Queue<ulong>(startingItemsMatch.Groups["item"].Captures.Select(c => ulong.Parse(c.Value)));

            var operationMatch = Regex.Match(lines[2], @"  Operation: new = old (?<operator>[*+]) (?<amount>\d+|old)");

            if (operationMatch.Groups["amount"].Value == "old")
            {
                Operator = "pow";
            }else
            {
                Operator = operationMatch.Groups["operator"].Value;
                OperatorAmount = int.Parse(operationMatch.Groups["amount"].Value);
            }
            
            var testMatch = Regex.Match(lines[3], @"  Test: divisible by (?<amount>\d+)");
            TestDivider = int.Parse(testMatch.Groups["amount"].Value);

            var actionRegex = new Regex(@"    If (true|false): throw to monkey (?<monkey>\d+)");
            var actionTrueMatch = actionRegex.Match(lines[4]);
            var actionFalseMatch = actionRegex.Match(lines[5]);

            TrueAction = int.Parse(actionTrueMatch.Groups["monkey"].Value);
            FalseAction = int.Parse(actionFalseMatch.Groups["monkey"].Value);

        }

        public int FalseAction { get; set; }

        public int TrueAction { get; set; }

        public int TestDivider { get; }

        public int OperatorAmount { get; }

        public string Operator { get;  }
        
        public int InspectedItems { get; private set; }

        public List<ThrowAction> InspectItems(int worryLevelDivide = 3, int superModulo = 0)
        {
            var result = new List<ThrowAction>();
            while (Items.Count > 0)
            {
                var item = Items.Dequeue();
                var level = Operate(item);
                var dividedLevel = level / (ulong)worryLevelDivide;
                if (superModulo > 0)
                    dividedLevel %= (ulong)superModulo;
                result.Add(new ThrowAction(dividedLevel % (ulong)TestDivider == 0 ? TrueAction : FalseAction, dividedLevel));
                InspectedItems++;
            }

            return result;
        }

        private ulong Operate(ulong value) => Operator switch
        {
            "*" => value * (ulong)OperatorAmount,
            "+" => value + (ulong)OperatorAmount,
            "pow" => value * value
        };
    }
}