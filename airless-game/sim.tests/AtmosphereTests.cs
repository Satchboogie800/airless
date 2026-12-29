namespace Sim.Tests;

public class AtmosphereTests
{
    static HeatGrid Ring()   // closed 5 × 5 ring, 9 tiles inside
    {
        var g = new HeatGrid(10, 10);
        for (int i = 2; i <= 6; i++)
        {
            g.Mat[i, 2] = g.Mat[i, 6] = TileMaterials.Steel;
            g.Mat[2, i] = g.Mat[6, i] = TileMaterials.Steel;
        }
        return g;
    }

    [Fact]
    public void SplittingARoomKeepsAllGas()
    {
        var g = Ring();
        var air = new Atmosphere(g);
        air.Rooms[1].N2 = 60;

        for (int y = 3; y <= 5; y++) g.Mat[4, y] = TileMaterials.Steel;   // wall down the middle
        air.Rebuild(g);

        Assert.Equal(2, air.Rooms.Count);
        Assert.Equal(30.0, air.Rooms[1].N2, 6);
        Assert.Equal(30.0, air.Rooms[2].N2, 6);
        Assert.Equal(3.0, air.Rooms[1].Volume, 6);
    }
}