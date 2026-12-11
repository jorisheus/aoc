namespace AOC26.Infra;

internal class SolverAttribute(int dayIndex, int puzzleIndex) : Attribute
{
    public int DayIndex { get; } = dayIndex;
    public int PuzzleIndex { get; } = puzzleIndex;
    public string Name => $"Day {DayIndex}, puzzle {PuzzleIndex}";
}
