namespace Sim.Tests;

public class RoomFinderTests
{
    static HeatGrid Ring()   // 10 × 10 map with a closed 5 × 5 steel ring
    {
        var g = new HeatGrid(10, 10);
        for (int i = 2; i <= 6; i++)
        {
            g.Mat[i, 2] = g.Mat[i, 6] = TileMaterials.Steel;
            g.Mat[2, i] = g.Mat[6, i] = TileMaterials.Steel;
        }
        return g;
    }
    static HeatGrid OpenRing()   // 10 × 10 map with a closed 5 × 5 steel ring
    {
        var g = new HeatGrid(10, 10);
        for (int i = 2; i <= 6; i++)
        {
            g.Mat[i, 2] = g.Mat[i, 6] = TileMaterials.Steel;
            g.Mat[2, i] = g.Mat[6, i] = TileMaterials.Steel;
        }
        g.Mat[2, 4] = null;
        return g;
    }

    [Fact]
    public void ClosedRingIsARoomWithNineTiles()
    {
        var id = RoomFinder.Find(Ring());
        Assert.Equal(9, id.Cast<int>().Count(n => n == 1));
        Assert.Equal(RoomFinder.Outside, id[0, 0]);
    }

    [Fact]
    public void OpenRingIsNotARoom()
    {
        var id = RoomFinder.Find(OpenRing());
        Assert.Equal(RoomFinder.Outside, id[0, 0]);
        Assert.Equal(RoomFinder.Outside, id[5, 5]);
        Assert.Equal(0, id.Cast<int>().Count(n => n > 0));
    }
}