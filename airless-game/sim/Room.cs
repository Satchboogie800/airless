namespace Sim;

public class Room
{
    public double Volume;             // m³, 1 per tile
    public double O2, N2, CO2;        // mol
    public double T = 293.15;         // kelvin, fixed for now

    public double Total => O2 + N2 + CO2;
    public double Pressure => Gas.Pressure(Total, T, Volume);
}