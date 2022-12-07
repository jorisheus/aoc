using System.Text.RegularExpressions;

public class HelperDay7 : ILittleHelper
{
    public string SolvePuzzle(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var structure = BuildStructure(lines);

        var totalsize = TotalOfDirsUnder(structure, 100000);
        var dirSizeToRemove = DirectoryToRemove(structure, 70000000, 30000000).Size;
        
        return totalsize + Environment.NewLine + dirSizeToRemove;
    }

    public int TotalOfDirsUnder(Directory structure, int maxSize)
    {
        var runningTotal = structure.Directories.Where(d => d.Value.Size <= maxSize).Sum(d => d.Value.Size);
        runningTotal += structure.Directories.Sum(d => TotalOfDirsUnder(d.Value, maxSize));
        return runningTotal;
    }
    
    public Directory DirectoryToRemove(Directory structure, int disksize, int requiredUnusedSpace)
    {
        var unusedSpace = disksize - structure.Size;
        var neededSpace = requiredUnusedSpace - unusedSpace;

        var directories = GetDirectoriesAboveSize(structure, neededSpace);
        return directories.OrderBy(d => d.Size).First();
    }

    public List<Directory> GetDirectoriesAboveSize(Directory structure, int minSize)
    {
        var dirs = structure.Directories.Where(d => d.Value.Size >= minSize).Select(d => d.Value).ToList();
        dirs.AddRange(structure.Directories.SelectMany(d => GetDirectoriesAboveSize(d.Value, minSize)));
        return dirs;
    }

    public Directory BuildStructure(string[] lines)
    {
        var root = new Directory
        {
            Name = "root"
        };

        var currentDir = root;

        foreach (var line in lines)
        {
            var cdCommand = Regex.Match(line, @"\$ cd (.*)");
            if (cdCommand.Success)
            {
                var dir = cdCommand.Groups[1].Value;
                
                if (dir == "/")
                {
                    currentDir = root;
                    continue;
                }

                if (dir == "..")
                {
                    currentDir = currentDir.Parent;
                    continue;
                }

                if (!currentDir.Directories.ContainsKey(dir))
                {
                    currentDir.Directories.Add(dir, new Directory{Name = dir, Parent = currentDir});
                }

                currentDir = currentDir.Directories[dir];
            }
            else if (line == "$ ls")
            {
                continue;
            }
            else 
            {
                var dirListing = Regex.Match(line, @"dir (.*)");
                if (dirListing.Success)
                {
                    var dir = dirListing.Groups[1].Value;
                    if (!currentDir.Directories.ContainsKey(dir))
                    {
                        currentDir.Directories.Add(dir, new Directory{Name = dir, Parent = currentDir});
                    }
                }
                else
                {
                    var fileListing = Regex.Match(line, @"([0-9]+) (.*)");
                    if (fileListing.Success)
                    {
                        currentDir.Files.Add(new File(fileListing.Groups[2].Value, int.Parse(fileListing.Groups[1].Value)));
                    }
                }
            }
        }

        return root;
    }
    
    public class Directory
    {
        public string Name { get; set; }
        
        public Directory Parent { get; set; }
        public Dictionary<string, Directory> Directories { get; } = new();
        public List<File> Files { get; } = new();

        public int Size => Directories.Sum(d => d.Value.Size) + Files.Sum(f => f.Size);
    }

    public record File(string Name, int Size);


}