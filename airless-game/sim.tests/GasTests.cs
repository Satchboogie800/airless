namespace Sim.Tests;

public class GasTests
{
    [Fact]
    public void NormalAirIn20CubicMetres()
    {
        double p = Gas.Pressure(831.47, 293.15, 20.0);
        Assert.InRange(p, 101300.0, 101350.0);
    }
}