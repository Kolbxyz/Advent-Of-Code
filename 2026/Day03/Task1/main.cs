var grid = File.ReadAllLines("./2026/Day03/input");
int h = grid.Length, w = grid[0].Length;
long count = 0;

for (int r = 0; r < h; r++)
    for (int c = 0; c < w; c++)
    {
        if (grid[r][c] != '#') continue;

        for (int d = 1; r + d < h && c + d < w; d++)
            if (grid[r][c + d] == '#'
             && grid[r + d][c] == '#'
             && grid[r + d][c + d] == '#')
                count++;
    }

Console.WriteLine(count);
