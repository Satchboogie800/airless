using Godot;
using Sim;

public partial class GridView : Node2D
{
    const int TileSize = 10;
    HeatGrid grid = new(64, 64);

    public override void _Ready()
    {
        for (int x=0; x < grid.Width; x++)
			for (int y=0; y < grid.Height; y++)
			{
				grid.Mat[x, y] = TileMaterials.Copper;
				grid.T[x, y] = 300;
			}
		for (int x=25; x < 35; x++)
			for (int y=28; y < 32; y++)
			{
				grid.T[x, y] = 1000;
			}
    }

    public override void _PhysicsProcess(double delta)
    {
        for (int i=0; i < 60; i++)
		{
			grid.Step(0.1);
			grid.T[32, 32] = 1000;
		}
		QueueRedraw();
    }

    public override void _Draw()
    {
		for (int x=0; x < grid.Width; x++)
			for (int y=0; y < grid.Height; y++)
			{
				double t = Mathf.Clamp((grid.T[x, y] - 300) / 700, 0.0, 1.0);
				t = Mathf.Sqrt(t);   // makes slight warming easier to see
				var c = Color.FromHsv((float)(0.66 * (1 - t)), 1, 1);
				DrawRect(new Rect2(x*TileSize, y*TileSize, TileSize, TileSize), c);
			}
        // TODO: for every tile: temperature → colour → DrawRect
    }
}