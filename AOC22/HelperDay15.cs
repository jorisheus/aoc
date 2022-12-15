using System.Drawing;
using System.Text.RegularExpressions;

public class HelperDay15 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var pairs = lines.Select(l => new Pair(l)).ToList();

        var maxSearch = 4000000;
        for(int y = 0; y < maxSearch + 1; y++)
        {
            var knownRanges = pairs.Select(p => p.GetKnownRangeAt(y, 0, maxSearch)).ToList();
            var unknowns = new List<Range>(){new Range(0, maxSearch)};
            foreach (var knownRange in knownRanges)
            {
                var unknownsToRemove = new List<Range>();
                var unknownsToAdd = new List<Range>();
                // ###############
                // ....AAA........
                // ####...########
                // ..AAAAAAA......
                // ##.......######
                // ...........AA..
                // ##.......##..##
                foreach (var unknown in unknowns)
                {
                    // ....####....
                    // ..AAA.......
                    // ......AAA...
                    // ......A.....
                    // AA..........
                    if (knownRange.End.Value >= unknown.Start.Value && knownRange.Start.Value <= unknown.End.Value)
                    {
                        // completely overlaps
                        // ....####....
                        // ..AAAAAAA...
                        if (knownRange.Start.Value <= unknown.Start.Value && knownRange.End.Value >= unknown.End.Value)
                        {
                            unknownsToRemove.Add(unknown);
                            continue;
                        }
                        
                        // ....####....
                        // ..AAA.......
                        if (knownRange.Start.Value <= unknown.Start.Value)
                        {
                            //Trim from start
                            unknownsToRemove.Add(unknown);
                            unknownsToAdd.Add(new Range(knownRange.End.Value + 1, unknown.End));
                            continue;
                        }
                        
                        // ....####....
                        // ......AAA...
                        if (knownRange.End.Value >= unknown.End.Value)
                        {
                            //Trim from end
                            unknownsToRemove.Add(unknown);
                            unknownsToAdd.Add(new Range(unknown.Start, knownRange.Start.Value - 1));
                            continue;
                        }
                        
                        // ....####....
                        // ......A.....
                        //Split
                        unknownsToRemove.Add(unknown);
                        unknownsToAdd.Add(new Range(unknown.Start, knownRange.Start.Value - 1));
                        unknownsToAdd.Add(new Range(knownRange.End.Value + 1, unknown.End));
                    }
                }

                foreach (var range in unknownsToRemove)
                {
                    unknowns.Remove(range);
                }
                unknowns.AddRange(unknownsToAdd);
            }
            
            if(unknowns.Any())
                return $"x={unknowns[0].Start.Value}, y={y}, freq={(ulong)y + ((ulong)unknowns[0].Start.Value) * 4000000}";
        }

        return "not found";
    }


    public class Pair
    {
        public Pair(string line)
        {
            
            //Sensor at x=1741021, y=3231978: closest beacon is at x=1571469, y=3023534
            var r = new Regex(@"Sensor at x=([-\d]+), y=([-\d]+): closest beacon is at x=([-\d]+), y=([-\d]+)");
            var m = r.Match(line);
            Sensor = new Point(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value));
            Beacon = new Point(int.Parse(m.Groups[3].Value), int.Parse(m.Groups[4].Value));
            Radius = Math.Abs(Beacon.X - Sensor.X) + Math.Abs(Beacon.Y - Sensor.Y);
        }

        public Point Beacon { get; set; }

        public Point Sensor { get; set; }

        public int Radius { get; }

        public int[] GetKnownRangeAt(int y)
        {
            if (y < Sensor.Y - Radius) return Array.Empty<int>();
            if (y > Sensor.Y + Radius) return Array.Empty<int>();

            var distanceX = Radius - Math.Abs(y - Sensor.Y);
            return Enumerable.Range(Sensor.X - distanceX, distanceX * 2 + 1).ToArray();
        }
        
        public Range GetKnownRangeAt(int y, int minX, int maxX)
        {
            if (y < Sensor.Y - Radius) return new Range();
            if (y > Sensor.Y + Radius) return new Range();

            var distanceX = Radius - Math.Abs(y - Sensor.Y);
            var min = Math.Max(minX, Sensor.X - distanceX);
            var max = Math.Min(maxX, Sensor.X + distanceX);
            return new Range(min, max);
        }
    }

}