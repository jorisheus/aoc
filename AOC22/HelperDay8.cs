using System.Text.RegularExpressions;

public class HelperDay8 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var grid = ReadGrid(input.Split(Environment.NewLine));
        
        return GetVisibilityCount(grid) + Environment.NewLine + GetHighestDistanceScore(grid);
    }

    public int GetVisibilityCount(int[][] grid)
    {
        var xLength = grid[0].Length;
        var visibilityCount = grid.Length * 2 + (xLength - 2) * 2;
        
        for(int y = 1; y< grid.Length - 1; y++)
        {
            for (int x = 1; x < xLength - 1; x++)
            {
                var compareTo = grid[y][x];
                
                
                var compareArray = new int[]
                {
                    GetHightest(grid, new Range(x, x), new Range(0, y - 1)),
                    GetHightest(grid, new Range(x, x), new Range(y + 1, grid.Length - 1)),
                    GetHightest(grid, new Range(0, x - 1), new Range(y, y)),
                    GetHightest(grid, new Range(x + 1, xLength - 1), new Range(y, y))
                };
                if (compareArray.Any(c => c < compareTo))
                    visibilityCount++;
            }
        }

        return visibilityCount;
    }

    private int GetHightest(int[][] grid, Range xr, Range yr)
    {
        var highest = 0;
        for (int y = yr.Start.Value; y <= yr.End.Value; y++)
        for (int x = xr.Start.Value; x <= xr.End.Value; x++)
        {
            if (highest < grid[y][x])
                highest = grid[y][x];
        }

        return highest;
    }
    
    public int GetHighestDistanceScore(int[][] grid)
    {
        var xLength = grid[0].Length;
        var highestDistanceScore = 0;
        
        for(int y = 1; y< grid.Length - 1; y++)
        {
            for (int x = 1; x < xLength - 1; x++)
            {
                var score = GetDistanceScore(grid, x, y);
                if (score > highestDistanceScore)
                    highestDistanceScore = score;
            }
        }

        return highestDistanceScore;
    }

    public int GetDistanceScore(int[][] grid, int x, int y)
    {
        var linex = grid[y].Skip(x).ToArray();
        var linexBefore = grid[y].Take(x + 1).Reverse().ToArray();
        var lineY = new int[grid.Length];
        for (int ypos = 0; ypos < grid.Length; ypos++)
            lineY[ypos] = grid[ypos][x];
        
        var liney = lineY.Skip(y).ToArray();
        var lineyBefore = lineY.Take(y + 1).Reverse().ToArray();

        return
            GetDistanceToNext(linex) *
            GetDistanceToNext(linexBefore) *
            GetDistanceToNext(liney) *
            GetDistanceToNext(lineyBefore);
    }
    
    private int GetDistanceToNext(int[] line)
    {
        if (line.Length == 1) return 0;
        for (int y = 1; y< line.Length; y ++)
        {
            if (line[0] <= line[y])
                return y;
        }

        return line.Length - 1;
    }

    public int[][] ReadGrid(string[] rows)
    {
        var result = new int[rows.Length][];
        for(int y = 0; y< rows.Length; y++)
        {
            var inputRow = rows[y];
            var row = result[y] = new int[inputRow.Length];
            for (int x = 0; x < inputRow.Length; x++)
            {
                row[x] = int.Parse(inputRow[x].ToString());
            }
        }

        return result;
    }
}