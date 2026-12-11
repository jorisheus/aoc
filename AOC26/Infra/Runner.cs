using System.Reflection;
using Spectre.Console;
using Spectre.Console.Cli;

namespace AOC26.Infra;

internal sealed class Runner(
    IEnumerable<ISolver> utilities
) : AsyncCommand<Runner.RunnerSettings>
{
    private const string Quit = "Solved it all.";

    public sealed class RunnerSettings : CommandSettings
    {
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        RunnerSettings settings,
        CancellationToken cancellationToken
    )
    {
        // The menu is the set of registered utilities, named by their [BricoleurUtility] attribute;
        // the ones marked Disabled are left out.
        var solvers = utilities
            .Select(utility => (Declaration: DeclarationOf(utility), Utility: utility))
            .OrderByDescending(u => u.Declaration.DayIndex)
            .ThenByDescending(u => u.Declaration.PuzzleIndex)
            .ToList();

        var choices = solvers
            .Select(s => s.Declaration.Name)
            .Append(Quit)
            .ToList();

        while (true)
        {
            var work = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title(
                        $":santa_claus: [italic hotpink]HOHOHO, lesssgoooo! What shall we solve today?[/]")
                    .PageSize(10)
                    .AddChoices(choices));

            if (work == Quit)
            {
                AnsiConsole.MarkupLine("[bold green1]:santa_claus: Ok, BYE![/]");
                return 0;
            }

            var solver = solvers.Single(s => s.Declaration.Name == work);
            var specific = $"PuzzleInput/{solver.Declaration.DayIndex}-{solver.Declaration.PuzzleIndex}.txt";
            var day = $"PuzzleInput/{solver.Declaration.DayIndex}.txt";
            
            var input = await File.ReadAllTextAsync(
                File.Exists(specific) ? specific : day, cancellationToken);

            AnsiConsole.Reset();
            for (int j = 0; j < 5; j++)
            for (int i = 0; i < AnsiConsole.Console.Profile.Width / 2; i++)
                AnsiConsole.Markup(Random.Shared.NextDouble() > 0.5 ? ":christmas_tree:" : "  ");
            AnsiConsole.MarkupLine(
                $"[bold green1]:christmas_tree:[/] [bold blue]Let's solve {solver.Declaration.Name}![/]:christmas_tree:");
            AnsiConsole.WriteLine();

            solver.Utility.Solve(input);

            AnsiConsole.WriteLine();
        }
    }

    private static SolverAttribute DeclarationOf(ISolver utility) =>
        utility.GetType().GetCustomAttribute<SolverAttribute>()
        ?? throw new InvalidOperationException(
            $"{utility.GetType().Name} is missing a [Solver(\"...\")] name.");
}