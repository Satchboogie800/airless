namespace Sim;

public static class RoomFinder
{
    public static readonly int Unvisited = -2;
    public static readonly int Wall = -1;
    public static readonly int Outside = 0;
    static readonly (int dx, int dy)[] Neighbours = { (1, 0), (-1, 0), (0, 1), (0, -1) };

    public static int[,] Find(HeatGrid grid)
    {
        var id = new int[grid.Width, grid.Height];
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
                if (grid.Mat[x, y] == null) id[x, y] = Unvisited;   // wall
                else id[x, y] = Wall;

        int nextRoom = 1;
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
                if (id[x, y] != Unvisited) continue;

                var tiles = new List<(int x, int y)>();    // all tiles of this area
                var queue = new Queue<(int x, int y)>();
                bool touchesEdge = false;

                id[x, y] = nextRoom;                       // mark, then add
                queue.Enqueue((x, y));

                while (queue.Count > 0)
                {
                    var (cx, cy) = queue.Dequeue();
                    tiles.Add((cx, cy));

                    foreach (var (dx, dy) in Neighbours)
                    {
                        int nx = cx + dx, ny = cy + dy;
                        if (nx < 0 || nx >= grid.Width || ny < 0 || ny >= grid.Height) { touchesEdge = true; continue; }
                        if (id[nx, ny] == Unvisited)
                        {
                            id[nx, ny] = nextRoom;
                            queue.Enqueue((nx, ny));
                        }
                    }
                }

                if (touchesEdge)
                {
                    foreach (var (tx, ty) in tiles) id[tx, ty] = Outside;   // mark all as wall
                }
                else nextRoom++;
            }
        return id;
    }
}