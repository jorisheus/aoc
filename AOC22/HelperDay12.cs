using System.Drawing;

public class HelperDay12 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var grid = new Grid(input.Split(Environment.NewLine));

        grid.FillGrid();
        var distance = grid.GetDistanceAtEnd();
        
        grid.EmptyGrid();
        var shortest = grid.FillGridPartTwo();
        
        return distance + Environment.NewLine + shortest;
    }

    public class Grid
    {
        private readonly Vector[][] _grid;
        private readonly Point _start;
        private readonly Point _end;
        private readonly Point _bounds;

        public Grid(string[] input)
        {
            _bounds = new Point(input[0].Length, input.Length);
            _grid = new Vector[_bounds.Y][];
            for (int y = 0; y < _bounds.Y; y++)
            {
                if (input[y].IndexOf('S') > -1)
                    _start = new Point(input[y].IndexOf('S'), y);
                if (input[y].IndexOf('E') > -1)
                    _end = new Point(input[y].IndexOf('E'), y);
                _grid[y] = input[y].Select((c, x) => new Vector(x, y, c)).ToArray();
            }
        }

        public void FillGrid()
        {
            
            var toVisit = new Queue<Vector>();
            toVisit.Enqueue(_grid[_start.Y][_start.X]);
            WalkGrid(toVisit);

            /*toVisit = new Queue<Vector>(_grid.SelectMany(g => g.Where(r => r.Distance != int.MaxValue).Select(r => r)));
            WalkGrid(toVisit);*/
        }
        
        public int FillGridPartTwo()
        {
            var options = _grid.SelectMany(r => r.Where(c => c.Altitude == 'a').Select(c => c)).ToList();

            var minPath = int.MaxValue;
            foreach (var option in options)
            {
                option.Distance = 0;
                var toVisit = new Queue<Vector>();
                toVisit.Enqueue(option);
                WalkGrid(toVisit);    
                if(minPath > GetDistanceAtEnd())
                {
                    minPath = GetDistanceAtEnd();
                    Console.WriteLine($"Found lower distance: {minPath}");
                }

                EmptyGrid();
            }

            return minPath;
        }

        public void EmptyGrid()
        {
            foreach (var vector in _grid.SelectMany(v => v))
            {
                vector.Distance = int.MaxValue;
                vector.Enqueued = false;
                vector.Visited = false;
            }
        }

        private void WalkGrid(Queue<Vector> toVisit)
        {
            var currentAlt = '`';

            while (toVisit.Count > 0)
            {
                var v = toVisit.Dequeue();
                v.Visited = true;
                if (currentAlt != v.Altitude)
                {
                    currentAlt = v.Altitude;
                    //Console.WriteLine($"{currentAlt}: {v.Distance:000}: {v.X:000}.{v.Y:000}: {toVisit.Count:000000}");
                }

                var neighbours = new List<Vector>();
                if (v.Y > 0)  neighbours.Add(_grid[v.Y - 1][v.X]);
                if (v.X > 0)  neighbours.Add(_grid[v.Y][v.X - 1]);
                if (v.Y < _bounds.Y - 1)  neighbours.Add(_grid[v.Y + 1][v.X]);
                if (v.X < _bounds.X - 1)  neighbours.Add(_grid[v.Y][v.X + 1]);

                foreach (var neighbour in neighbours)
                { 
                    if (neighbour.Altitude <= v.Altitude + 1)
                    {
                        if (neighbour.Distance > v.Distance + 1)
                        {
                            neighbour.Distance = v.Distance + 1;
                            neighbour.Visited = false;
                            neighbour.Enqueued = false;
                            if (neighbour.X == _end.X && neighbour.Y == _end.Y)
                                return;
                        }
                        //Abcdcc
                        //abcdbc
                        //abcdEd
                        
                        if(neighbour is {Visited: false, Enqueued: false})
                        {
                            neighbour.Enqueued = true;
                            toVisit.Enqueue(neighbour);
                        }
                    }
                }
            }
        }

        public int GetDistanceAtEnd()
        {
            return _grid[_end.Y][_end.X].Distance;
        }

    }

    public class Vector
    {
        public int X { get; }
        public int Y { get; }
        public char Altitude { get; init; }
        public int Distance { get; set; } = int.MaxValue;
        public bool Visited { get; set; }
        public bool Enqueued { get; set; }
        
        public Vector(int x, int y, char altitude)
        {
            X = x;
            Y = y;
            Altitude = altitude == 'S' ? 'a' : altitude == 'E' ? 'z' : altitude;
            if (altitude == 'S') Distance = 0;
        }
    }
}