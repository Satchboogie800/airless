namespace Sim;

public class HeatGrid
{
    public readonly int Width, Height;
    public readonly double[,] T;            // kelvin
    public readonly TileMaterial?[,] Mat;   // null = vacuum

    public HeatGrid(int width, int height)
    {
        Width = width;
        Height = height;
        T = new double[width, height];
        Mat = new TileMaterial?[width, height];
    }

    public static double Conductance(TileMaterial a, TileMaterial b)
    {
        double g1 = 2*a.K;
        double g2 = 2*b.K;
        return 1.0 / (1.0/g1 + 1.0/g2);
    }

    public void Step(double dt)
    {
        var dQ = new double[Width, Height];
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var m = Mat[x, y];
                if (m == null) continue;

                if (x+1 < Width)
                {
                    var right = Mat[x+1, y];
                    if (right != null)
                    {
                        double g = Conductance(m, right);
                        double dT = T[x+1, y] - T[x, y];
                        dQ[x, y] += g * dT * dt;
                        dQ[x+1, y] -= g * dT * dt;
                    }
                }
                if (y+1 < Height)
                {
                    var bottom = Mat[x, y+1];
                    if (bottom != null)
                    {
                        double g = Conductance(m, bottom);
                        double dT = T[x, y+1] - T[x, y];
                        dQ[x, y] += g * dT * dt;
                        dQ[x, y+1] -= g * dT * dt;
                    }
                }
            }
        }
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var m = Mat[x, y];
                if (m == null) continue;

                T[x, y] += dQ[x, y] / m.C;
            }
        }
    }
}