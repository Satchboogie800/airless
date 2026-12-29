namespace Sim;

// K = thermal conductivity in W/(m·K)
// C = heat capacity of one 1 m³ tile in J/K, divided by 1000 for game speed
public record TileMaterial(string Name, double K, double C);

public static class TileMaterials
{
    // C = density * specific heat / 1000
    public static readonly TileMaterial Copper     = new("Copper", 385, 8960 * 385 / 1000.0);
    public static readonly TileMaterial Steel      = new("Steel", 50, 7850 * 500 / 1000.0);
    public static readonly TileMaterial Glass      = new("Glass", 1.05, 2500 * 840 / 1000.0);
    public static readonly TileMaterial Insulation = new("Insulation", 0.08, 50);
}