namespace AOC22;

public class HelperDay18 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var blocks = input.Split(Environment.NewLine).Select(Block.FromInput).ToList();

        for (var x = 0; x < blocks.Count - 1; x++)
        {
            var block = blocks[x];
            for (var y = x + 1; y < blocks.Count; y++)
            {
                block.AddNeighbour(blocks[y]);
            }
        }

        var maxX = blocks.MaxBy(b => b.X)!.X;
        var maxY = blocks.MaxBy(b => b.Y)!.Y;
        var maxZ = blocks.MaxBy(b => b.Z)!.Z;

        var grid = Enumerable.Range(0, maxX + 2).Select(x =>
                Enumerable.Range(0, maxY + 2)
                    .Select(y => Enumerable.Range(0, maxZ + 2).Select(z => new Air(x, y, z)).ToArray()).ToArray())
            .ToArray();
        foreach (var block in blocks)
        {
            grid[block.X][block.Y][block.Z].Block = block;
        }

        var pti = new Queue<Air>();
        pti.Enqueue(grid[0][0][0]);

        for(var x = 0; x < maxX + 1; x++) 
        for(var y = 0; y < maxY + 1; y++) 
        for(var z = 0; z < maxZ + 1; z++)
        {
            pti.Enqueue(grid[x][y][0]);
            pti.Enqueue(grid[x][y][maxZ + 1]);
            pti.Enqueue(grid[x][0][z]);
            pti.Enqueue(grid[x][maxY + 1][z]);
            pti.Enqueue(grid[0][y][z]);
            pti.Enqueue(grid[maxX + 1][y][z]);
        }
        
        /*
         *
         * ........
         * .####...
         * .#..#...
         * #...#...
         * .#...#..
         * ..#.#...
         * ..#.#...
         * ...#....
         *.........
         *
         *
         * 
         */

        while (pti.Count > 0)
        {
            var s = pti.Dequeue();
            if (s.Visited) continue;
            s.Visited = true;
            
            if (s.Block != null) continue;
            s.OpenSpace = true;
            
            var neighbours = new List<Air>();
            if(s.X > 0) neighbours.Add(grid[s.X -1][s.Y][s.Z]);
            if(s.X < grid.Length - 1) neighbours.Add(grid[s.X + 1][s.Y][s.Z]);
            if(s.Y > 0) neighbours.Add(grid[s.X][s.Y -1][s.Z]);
            if(s.Y < grid[0].Length - 1) neighbours.Add(grid[s.X][s.Y + 1][s.Z]);
            if(s.Z > 0) neighbours.Add(grid[s.X][s.Y][s.Z -1]);
            if(s.Z < grid[0][0].Length - 1) neighbours.Add(grid[s.X][s.Y][s.Z + 1]);
            
            foreach (var neighbour in neighbours)
            {
                if (neighbour.Block == null)
                {
                    neighbour.OpenSpace = true;
                    if(!neighbour.Visited)
                        pti.Enqueue(neighbour);
                }
            }
        }

        return (blocks.Sum(b => b.GetSidesWithOpenAir(grid))).ToString();
    }
/*
 * 2,2,2
1,2,2
3,2,2
2,1,2
2,3,2
2,2,1
2,2,3
2,2,4
2,2,6
1,2,5
3,2,5
2,1,5
2,3,5

2,2,5
X
- 1,2,5
- 3,2,5

Y
- 2,1,5
- 2,3,5

Z
- 2,2,4
- 2,2,6


 */

    public record Block(int X, int Y, int Z)
    {
        private readonly List<Block> _neighbours = new();
        public void AddNeighbour(Block b)
        {
            var dx = Math.Abs(b.X - X);
            var dy = Math.Abs(b.Y - Y);
            var dz = Math.Abs(b.Z - Z);
            var deltas = new[] {dx, dy, dz};

            if (deltas.Count(d => d == 0) == 2 && deltas.Count(d => d == 1) == 1)
            {
                _neighbours.Add(b);
                b._neighbours.Add(this);
            }
        }

        public int SidesCovered => _neighbours.Count;
        public int SidesExposed => 6 - SidesCovered;

        public int GetSidesWithOpenAir(Air[][][] grid)
        {
            var neighbours = new List<Air>();
            var edges = 0;
            if(X > 0) neighbours.Add(grid[X -1][Y][Z]); else edges++;
            if(X < grid.Length - 1) neighbours.Add(grid[X + 1][Y][Z]); else edges++;
            if(Y > 0) neighbours.Add(grid[X][Y -1][Z]); else edges++;
            if(Y < grid[0].Length - 1) neighbours.Add(grid[X][Y + 1][Z]); else edges++;
            if(Z > 0) neighbours.Add(grid[X][Y][Z -1]); else edges++;
            if(Z < grid[0][0].Length - 1) neighbours.Add(grid[X][Y][Z + 1]); else edges++;

            return neighbours.Count(n => n.OpenSpace) + edges;
        }

        public static Block FromInput(string line)
        {
            var els = line.Split(",");
            return new Block(
                int.Parse(els[0]),
                int.Parse(els[1]),
                int.Parse(els[2]));
        }
    }

    public record Air(int X, int Y, int Z)
    {
        public Block? Block { get; set; }
        public bool Visited { get; set; }
        public bool OpenSpace { get; set; }
    }
}