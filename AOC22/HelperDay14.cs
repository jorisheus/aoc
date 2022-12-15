using System.Data;
using System.Drawing;

public class HelperDay14 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var grid = new Grid(lines);
        grid.StartDripping();

        Console.Clear();
        var y = 0;
        foreach (var row in grid.Rocks)
        {
            Console.WriteLine(string.Join("", row.Select((r, x) => r ? "#" : (grid.Sand[y][x] ? "o" : "."))));
            y++;
        }

        var part2 = WithFloor(input, grid.Rocks.Length);

        return grid.SandCounter + Environment.NewLine + part2;
    }

    private int WithFloor(string input, int maxY)
    {
        var lines = input.Split(Environment.NewLine);
        lines = lines.Union( new []{$"-1000,{maxY + 1} -> 1000,{maxY + 1}"}).ToArray();
        var grid = new Grid(lines);
        grid.StartDripping();

        var y = 0;
        foreach (var row in grid.Rocks)
        {
            Console.WriteLine(string.Join("", row.Select((r, x) => r ? "#" : (grid.Sand[y][x] ? "o" : "."))));
            y++;
        }

        return grid.SandCounter;
    }

    public class Grid
    {
        private int _minX = int.MaxValue;
        private int _maxX;
        private int _maxY;

        public bool[][] Rocks { get; }
        public bool[][] Sand { get; }
        public int SandCounter { get; set; }

        public Grid(string[] lines)
        {
            var rockLocations = new List<Point>();
            foreach (var line in lines)
            {
                //498,4 -> 498,6 -> 496,6
                //503,4 -> 502,4 -> 502,9 -> 494,9
                var elements = line.Split(" -> ").Select(l =>
                {
                    var pos = l.Split(',');
                    return new Point(int.Parse(pos[0]), int.Parse(pos[1]));
                }).ToArray();
                var previous = elements[0];
                if (previous.X < _minX) _minX = previous.X;
                if (previous.X > _maxX) _maxX = previous.X;
                if (previous.Y > _maxY) _maxY = previous.Y;
                
                for (int i = 1; i < elements.Count(); i++)
                {
                    var countX = Math.Abs(previous.X - elements[i].X) + 1;
                    var startX = Math.Min(previous.X, elements[i].X);
                    var countY = Math.Abs(previous.Y - elements[i].Y) + 1;
                    var startY = Math.Min(previous.Y, elements[i].Y);
                    var xRange = Enumerable.Range(startX, countX);
                    var yRange = Enumerable.Range(startY, countY);

                    rockLocations.AddRange(xRange.SelectMany(x => yRange.Select(y => new Point(x, y))));
                    previous = elements[i];
                    if (previous.X < _minX) _minX = previous.X;
                    if (previous.X > _maxX) _maxX = previous.X;
                    if (previous.Y > _maxY) _maxY = previous.Y;
                }
            }

            Rocks = new bool[_maxY + 1][];
            Sand = new bool[_maxY + 1][];
            for (int row = 0; row < Rocks.Length; row++)
            {
                Rocks[row] = new bool[_maxX - _minX + 1];
                Sand[row] = new bool[_maxX - _minX + 1];
            }

            foreach (var rock in rockLocations)
            {
                Rocks[rock.Y][rock.X - _minX] = true;
            }

        }

        public void StartDripping()
        {
            while (true)
            {
                var sand = new Point(500 - _minX, 0);

                while (true)
                {
                    if (sand.Y + 1 > _maxY)
                        return;
                    
                    //Down
                    if (Rocks[sand.Y + 1][sand.X] || Sand[sand.Y + 1][sand.X])
                    {
                        if (sand.X - 1 < 0)
                            return;
                        //Left + down
                        if (Rocks[sand.Y + 1][sand.X - 1] || Sand[sand.Y + 1][sand.X - 1])
                        {
                            if (sand.X + 1 >= Rocks[0].Length)
                                return;
                            //Right + down
                            if (Rocks[sand.Y + 1][sand.X + 1] || Sand[sand.Y + 1][sand.X + 1])
                            {
                                //Allright, place yourself
                                Sand[sand.Y][sand.X] = true;
                                SandCounter++;
                                if (sand.Y == 0) return;
                                break;
                            }

                            sand = new Point(sand.X + 1, sand.Y + 1);
                            continue;
                        }
                        sand = new Point(sand.X - 1, sand.Y + 1);
                        continue;
                    }
                    sand = new Point(sand.X, sand.Y + 1);
                }
            }
        }
        
        public void StartDrippingWithFloor()
        {
            _maxY += 2;
            
            while (true)
            {
                var sand = new Point(500 - _minX, 0);

                while (true)
                {
                    if (sand.Y + 1 > _maxY)
                        return;
                    
                    //Down
                    if (Rocks[sand.Y + 1][sand.X] || Sand[sand.Y + 1][sand.X])
                    {
                        if (sand.X - 1 < 0)
                            return;
                        //Left + down
                        if (Rocks[sand.Y + 1][sand.X - 1] || Sand[sand.Y + 1][sand.X - 1])
                        {
                            if (sand.X + 1 >= Rocks[0].Length)
                                return;
                            //Right + down
                            if (Rocks[sand.Y + 1][sand.X + 1] || Sand[sand.Y + 1][sand.X + 1])
                            {
                                //Allright, place yourself
                                Sand[sand.Y][sand.X] = true;
                                SandCounter++;
                                break;
                            }

                            sand = new Point(sand.X + 1, sand.Y + 1);
                            continue;
                        }
                        sand = new Point(sand.X - 1, sand.Y + 1);
                        continue;
                    }
                    sand = new Point(sand.X, sand.Y + 1);
                }
            }
        }
    }

}