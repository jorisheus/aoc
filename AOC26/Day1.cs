using AOC26.Infra;
using Spectre.Console;

namespace AOC26;

public static class InputHelper
{
    public static int[] GetListOfNumbers(string input)
    {
        return input.Split(Environment.NewLine).Select(int.Parse).ToArray();
    }
}

internal abstract class Day1Base
{
    protected int MultiplyThreeOf(int[] list, bool getHighest)
    {
        var q = list.GroupBy(n => n, n => n)
            .Select(g => new { g.Key, Occurrence = g.Count() });

        q = getHighest ? 
            q.OrderByDescending(g => g.Occurrence) : 
            q.OrderBy(g => g.Occurrence);

        q = q.Take(3);

        var result = 1;
        foreach (var number in q)
        {
            result *= number.Key;
        }

        return result;
    }
}

[Solver(1, 1)]
internal class Day1(IAnsiConsole console) : Day1Base, ISolver
{
    public void Solve(string input)
    {
        Result = MultiplyThreeOf(InputHelper.GetListOfNumbers(input), true);
        console.Write(Result.ToString());
    }

    public long Result { get; private set; }
}

[Solver(1, 2)]
internal class Day1_2(IAnsiConsole console) : Day1Base, ISolver
{
    public void Solve(string input)
    {
        Result = MultiplyThreeOf(InputHelper.GetListOfNumbers(input), false);
        console.Write(Result.ToString());
    }

    public long Result { get; private set; }
}