public class HelperDay2 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var rounds = lines.Select(l => GameRound.FromRoundOne(l[0], l[2]));

        var line1 = rounds.Sum(r => r.MyValue + r.WinScore).ToString();
        
        rounds = lines.Select(l => GameRound.FromRoundTwo(l[0], l[2]));
        var line2 = rounds.Sum(r => r.MyValue + r.WinScore).ToString();

        return line1 + Environment.NewLine + line2;
    }
}

public record GameRound(
    RPC Elf,
    RPC Me)
{

    public static GameRound FromRoundOne(char elf, char me)
    {
        return new GameRound(Elf: elf == 'A' ? RPC.Rock : elf == 'B' ? RPC.Paper : RPC.Scissors,
            Me: me == 'X' ? RPC.Rock : me == 'Y' ? RPC.Paper : RPC.Scissors);
    }
    
    public static GameRound FromRoundTwo(char elf, char me)
    {
        var elfHand = elf == 'A' ? RPC.Rock : elf == 'B' ? RPC.Paper : RPC.Scissors;
        if (me == 'X') // I should lose
        {
            return new GameRound(Elf: elfHand,
                Me: elfHand == RPC.Rock ? RPC.Scissors : elfHand == RPC.Paper ? RPC.Rock : RPC.Paper);
        }
        if (me == 'Y') // We draw
        {
            return new GameRound(Elf: elfHand, Me: elfHand);
        }
        
        if (me == 'Z') // I should win
        {
            return new GameRound(Elf: elfHand,
                Me: elfHand == RPC.Rock ? RPC.Paper : elfHand == RPC.Paper ? RPC.Scissors : RPC.Rock);
        }

        throw new NotImplementedException();
    }

    public int MyValue => (int)Me;

    public int WinScore => Elf == Me ? 3 : //Draw
        (Elf == RPC.Paper && Me == RPC.Scissors || Elf == RPC.Scissors && Me == RPC.Rock || Elf == RPC.Rock && Me == RPC.Paper) ? 6 // Win 
        : 0; // Lose
}

public enum RPC
{
    Rock = 1,
    Paper = 2,
    Scissors = 3
}