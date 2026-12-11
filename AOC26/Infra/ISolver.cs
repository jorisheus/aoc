namespace AOC26.Infra;

public interface ISolver
{
    void Solve(string input);
    
    long Result { get; }
}
