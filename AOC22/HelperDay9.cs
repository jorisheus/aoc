using System.Drawing;

public class HelperDay9 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var motions = ReadMotions(input.Split(Environment.NewLine));
        //var motions = ReadMotions(_lines2);
        var grid = new Grid(1, false);
        foreach (var motion in motions)
        {
            grid.MoveHead(motion);
        }
        
        var grid2 = new Grid(9, false);
        foreach (var motion in motions)
        {
            grid2.MoveHead(motion);
        }
        
        return grid.History.Count + Environment.NewLine + grid2.History.Count;
    }

    public List<Motion> ReadMotions(string[] input)
    {

        return input.Select(i => new Motion(i[0], int.Parse(i.Substring(2)))).ToList();
    }

    public class Grid
    {
        private readonly bool _visualize;
        private int _iteration;
        public Point Head { get; set; }
        public Point[] Tails { get; set; }
        public List<Point> History { get; set; }

        public Grid(int tailCount, bool visualize)
        {
            _iteration = 0;
            _visualize = visualize;
            Head = new Point(0, 0);
            Tails = Enumerable.Range(0, tailCount).Select(r => new Point(0, 0)).ToArray();
            History = new List<Point>{Tails[^1]};
        }
        
        public void MoveHead(Motion motion)
        {
            for(int i =0; i< motion.Amount; i++)
            {
                var newHead = GetNewPosition(Head, motion.Direction);
                var newTail = GetMovedPosition(newHead, Tails[0]);
                Head = newHead;
                Tails[0] = newTail;
                for (int j = 1; j < Tails.Length; j++)
                {
                    var newPos = GetMovedPosition(Tails[j - 1], Tails[j]);
                    Tails[j] = newPos;
                }
                
                if(!History.Exists(t => t == Tails[^1]))
                    History.Add(Tails[^1]);
                
                if(_visualize)
                    DrawState(motion, i, ++_iteration);
            }
        }

        private Point GetMovedPosition(Point head, Point knot)
        {
            var dx = head.X - knot.X;
            var dy = head.Y - knot.Y;

            if (Math.Abs(dx) == 2 && dy == 0)
                return knot with {X = knot.X + dx / 2};
            if (Math.Abs(dy) == 2 && dx == 0)
                return knot with {Y = knot.Y + dy / 2};
            
            //Move diagonal
            if (Math.Abs(dx) == 2 && Math.Abs(dy) == 1)
                return new Point(knot.X + dx / 2, knot.Y + dy);
            if (Math.Abs(dy) == 2 && Math.Abs(dx) == 1)
                return new Point(knot.X + dx, knot.Y + dy / 2);
            
            //Move diagonal both directions
            if (Math.Abs(dy) == 2 && Math.Abs(dx) == 2)
                return new Point(knot.X + dx / 2, knot.Y + dy / 2);

            return knot;
        }
        
        private Point GetNewPosition(Point input, char direction)
        {
            switch (direction)
            {
                case 'U':
                    return input with {Y = input.Y -1};
                case 'D':
                    return input with {Y = input.Y +1};
                case 'L':
                    return input with {X = input.X-1};
                case 'R':
                    return input with {X = input.X+1};
            }

            throw new ArgumentOutOfRangeException();
        }

        public void DrawState(Motion m, int it, int iTotal)
        {
            var max = new Point(0, 0);
            var min = new Point(0, 0);
            foreach (var point in Tails)
            {
                if (max.X < point.X) max.X = point.X;
                if (max.Y < point.Y) max.Y = point.Y;
                if (min.X > point.X) min.X = point.X;
                if (min.Y > point.Y) min.Y = point.Y;
            }
            foreach (var point in History)
            {
                if (max.X < point.X) max.X = point.X;
                if (max.Y < point.Y) max.Y = point.Y;
                if (min.X > point.X) min.X = point.X;
                if (min.Y > point.Y) min.Y = point.Y;
            }

            if (max.X < Head.X) max.X = Head.X;
            if (max.Y < Head.Y) max.Y = Head.Y;
            if (min.X > Head.X) min.X = Head.X;
            if (min.Y > Head.Y) min.Y = Head.Y;

            var grid = Enumerable.Range(0, max.Y - min.Y + 1).Select(y => Enumerable.Range(0, max.X - min.X + 1).Select(x => '.').ToArray())
                .ToArray();
            foreach (var point in History)
                grid[point.Y - min.Y][point.X - min.X] = '#';

            grid[ - min.Y][ - min.X] = 's';
            for (var i = Tails.Length - 1; i >= 0 ; i--)
            {
                var point = Tails[i];
                grid[point.Y - min.Y][point.X - min.X] = (i+1).ToString()[0];
            }

            grid[Head.Y - min.Y][Head.X - min.X] = 'H';
            Console.Clear();
            
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"{m.Direction} {m.Amount:00}: {it + 1:00} = {iTotal:00000}");
            Console.WriteLine("---------------------------------------------------");
            foreach (var row in grid)
            {
                foreach (var c in row)
                {
                    Console.Write(c);
                }
                Console.SetCursorPosition(0, Console.CursorTop + 1);
            }

            Thread.Sleep(100);
        }
    }

    public record Motion(char Direction, int Amount)
    {
        
    }
}