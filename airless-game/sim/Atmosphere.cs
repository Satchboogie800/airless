namespace Sim;

public class Atmosphere
{
    public int[,] Id;
    public Dictionary<int, Room> Rooms = new();   // room number → room

    public Atmosphere(HeatGrid grid)
    {
        Id = new int[grid.Width, grid.Height];    // all 0 = Outside
        Rebuild(grid);
    }

    public void Rebuild(HeatGrid grid)
    {
        var newId = RoomFinder.Find(grid);
        var newRooms = new Dictionary<int, Room>();
        var remaining = new Dictionary<int, int>();

        for (int x=0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                if (Id[x,y] > 0 && newId[x,y] != RoomFinder.Wall)
                {
                    remaining[Id[x,y]] = remaining.GetValueOrDefault(Id[x,y]) + 1;
                }
            }
        }
        
        for (int x=0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                var id = newId[x,y];
                if (id<=0) continue;
                if (!newRooms.ContainsKey(id)) newRooms[id] = new Room();
                var room = newRooms[id];
                room.Volume +=1;

                var old = Id[x,y];
                if (old > 0)
                {
                    var oldRoom = Rooms[old];
                    var fraction = 1.0 / remaining[old];
                    room.O2 += oldRoom.O2 * fraction;
                    room.N2 += oldRoom.N2 * fraction;
                    room.CO2 += oldRoom.CO2 * fraction;
                }
            }
        }


        Id = newId;
        Rooms = newRooms;
    }
}