namespace Sim;

public static class Gas
{
    public const double R = 8.314;

    public static double Pressure(double moles, double kelvin, double volume)
        => moles * R * kelvin / volume;
}