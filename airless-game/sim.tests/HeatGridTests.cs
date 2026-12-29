namespace Sim.Tests;

public class HeatGridTests
{
    static readonly TileMaterial Steel = new("Steel", 50, 3800);

    [Fact]
    public void MiddleTileSettlesHalfway()
    {
        var g = new HeatGrid(3, 1);
        for (int x = 0; x < 3; x++) { g.Mat[x, 0] = Steel; g.T[x, 0] = 273.15; }

        for (int i = 0; i < 6000; i++)
        {
            g.T[0, 0] = 373.15;   // hold both ends
            g.T[2, 0] = 273.15;
            g.Step(0.1);
        }
        Assert.Equal(323.15, g.T[1, 0], 1);   // 1 decimal place
    }

    [Fact]
    public void CopperToInsulationBarelyConducts()
    {
        double g = HeatGrid.Conductance(TileMaterials.Copper, TileMaterials.Insulation);
        Assert.Equal(0.160, g, 3);   // 3 decimal places
    }

    [Fact]
    public void ConductanceIsSymmetric()
    {
        double ab = HeatGrid.Conductance(TileMaterials.Copper, TileMaterials.Steel);
        double ba = HeatGrid.Conductance(TileMaterials.Steel, TileMaterials.Copper);
        Assert.Equal(ab, ba, 9);
    }
    [Fact]
    public void EnergyIsConserved()
    {
        var g = new HeatGrid(4, 4);
        for (int x = 0; x < 4; x++)
            for (int y = 0; y < 4; y++)
            {
                g.Mat[x, y] = (x + y) % 2 == 0 ? TileMaterials.Copper : TileMaterials.Steel;
                g.T[x, y] = 273.15 + 20 * x + 5 * y;
            }
        g.Mat[1, 1] = null;   // one vacuum tile

        double before = Energy(g);
        for (int i = 0; i < 1000; i++) g.Step(0.1);

        Assert.Equal(1.0, Energy(g) / before, 9);
    }

    static double Energy(HeatGrid g)
    {
        double sum = 0;
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
                if (g.Mat[x, y] is TileMaterial m) sum += m.C * g.T[x, y];
        return sum;
    }
}

