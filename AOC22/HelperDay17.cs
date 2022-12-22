using System.Text;

namespace AOC22;

public class HelperDay17 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var blocks = new List<Block>
        {
            //  |...@@@@.|
            new Block(4, 1, new byte[] {0b00011110}),
            
            //  |....@...|
            //  |...@@@..|
            //  |....@...|
            new Block(3, 3, new byte[]
            {
                0b00001000,
                0b00011100,
                0b00001000
            }),
            //  |...@@@..|
            //  |.....@..|
            //  |.....@..|
            new Block(3, 3, new byte[]
            {
                0b00011100,
                0b00000100,
                0b00000100
            }),
            //0b00011110
            //  |...@....|
            //  |...@....|
            //  |...@....|
            //  |...@....|
            new Block(1, 4, new byte[]
            {
                0b00010000,
                0b00010000,
                0b00010000,
                0b00010000,
            }),
            //  |...@@...|
            //  |...@@...|
            new Block(2, 2, new byte[]
            {
                0b00011000,
                0b00011000,
            }),
        };

        var blockCount = 805;
        var grid = new Grid(7, input);
        for (long i = 0; i < blockCount; i++)
        {
            var block = blocks[(int)(i % 5)];
            grid.DropBlock(block);
            
            if(i % 1000 == 0)
                Console.WriteLine($"Fallen blocks at {(100 * i / (float)blockCount):00.0000}%; height is {grid.TotalHeight}");
            
        }
        
        /*
A// 2671 rows
B// 5952x voorkomen
C// in 10091000 blokken

D//totaal te vallen: 1000000000000

E: C/B // 1,695 blokken per reeks
F: D/E/// 589,970,501 reeksen
G: FxA// aantal rijen = 1,575,811,208,171

I: D%E// modulo blokken = 805
// 1316 rijen

// TOtaal = 1575811209487
         */
        
        var gridRev = grid.Rows.ToList();
        gridRev.Reverse();

        var b = new StringBuilder();
        foreach (var row in gridRev)
        {
            b.AppendLine($"|{string.Join(null, row.ToString("x2"))}|");
        }
        return b + grid.TotalHeight.ToString();
    }

    /*
|..@@@@.|
|.......|
|.......|
|.......|
+-------+
     */
    public class Grid
    {
        private readonly int _width;
        private readonly string _jetStreamInput;
        private List<byte> _rows = new();
        private Queue<char> _jetStream;
        private long _totalHeight = 0;

        public Grid(int width, string jetStream)
        {
            _width = width;
            _jetStreamInput = jetStream;
            _jetStream = new Queue<char>(jetStream);
        }

        public int HeightOfFallenBlocks => _rows.Count;
        public long TotalHeight => _totalHeight + _rows.Count;

        public List<byte> Rows => _rows;

        public void DropBlock(Block b)
        {
            /*if (HeightOfFallenBlocks >= 100000)
            {
                _totalHeight += 99900;
                _rows = _rows.Skip(99900).ToList();
            }*/
            
            var left = 2;

            //First, freefall three blocks
            for (int pushes = 0; pushes < 4; pushes++)
            {
                if (NextStreamToLeft())
                {
                    if (left > 0)
                        left--;
                }
                else
                {
                    if (left + b.Width < _width)
                        left++;
                }
            }
            
            
            //Drop from a height of three above the fallen block height.
            var height = HeightOfFallenBlocks + b.Height;

            while (true)
            {
                //Move down
                height--;

                if (height == 0)
                {
                    //Found bottom.
                    //Place it there
                    PlaceBlock(b, left, 1);
                    return;
                }

                //Check collisions at every level
                if (Collides(b, left, height))
                {
                    // Place one above where the collision would occur.
                    PlaceBlock(b, left, height + 1);
                    return;
                }
                
                //Push to left or right
                var newLeft = left;
                if (NextStreamToLeft())
                {
                    if (left > 0)
                        newLeft--;
                }
                else
                {
                    if (left + b.Width < _width)
                        newLeft++;
                }
                
                
                //Check for collisions, if any, don't do the move
                if (!Collides(b, newLeft, height))
                {
                    //Do the move
                    left = newLeft;
                }
            }
        }

        private bool NextStreamToLeft()
        {
            if (_jetStream.Count == 0)
                _jetStream = new Queue<char>(_jetStreamInput);
                
            //Push
            return _jetStream.Dequeue() == '<';
        }

        private bool Collides(Block b, int left, int height)
        {
            //Check collisions at every level
            for (int row = 0; row < b.Height; row++)
            {
                var gridRow = height - b.Height + row;
                if (gridRow > _rows.Count - 1) continue;
                if ((b.GetBLockAt(left, row) & _rows[gridRow]) > 0)
                    return true;
            }

            return false;
        }

        private void PlaceBlock(Block b, int left, int height)
        {
            for (int row = 0; row < b.Height; row++)
            {
                var gridRow = height - b.Height + row;
                if (gridRow > _rows.Count - 1) _rows.Add(0b00000000);
                _rows[gridRow] |= b.GetBLockAt(left, row);
            }
        }
    }


    public record Block(int Width, int Height, byte[] Rock)
    {
        public byte GetBLockAt(int left, int height)
        {
            var val = left - 2;
            if (val < 0)
                return (byte)(Rock[height] << -val);
            return (byte)(Rock[height] >> val);
        }
    }
}