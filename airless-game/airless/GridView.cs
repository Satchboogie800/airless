using Godot;
using Sim;

public partial class GridView : Node2D
{
    const int TileSize = 10;
    HeatGrid grid = new(64, 64);
	TileMaterial selectedMaterial = TileMaterials.Copper;

    bool TryGetMouseTile(out int x, out int y)
    {
        Vector2 pos = GetLocalMousePosition();
        x = Mathf.FloorToInt(pos.X / TileSize);
        y = Mathf.FloorToInt(pos.Y / TileSize);
        return x >= 0 && x < grid.Width && y >= 0 && y < grid.Height;
    }

    public override void _Ready()
    {
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
                grid.Mat[x, y] = null;  // vacuum
                grid.T[x, y] = 300;
            }
    }

    public override void _PhysicsProcess(double delta)
    {
        for (int i = 0; i < 60; i++)
        {
            grid.Step(0.1);
        }
		if (Input.IsMouseButtonPressed(MouseButton.Left))
		{
			if (TryGetMouseTile(out int x, out int y))
			{
				grid.Mat[x, y] = selectedMaterial;
			}
		}
		if (Input.IsMouseButtonPressed(MouseButton.Right))
		{
			if (TryGetMouseTile(out int x, out int y))
			{
				if (grid.Mat[x, y] != null) grid.T[x, y] = 1300;
			}
		}
		if (Input.IsKeyLabelPressed(Key.Key1)) selectedMaterial = TileMaterials.Copper;
		if (Input.IsKeyLabelPressed(Key.Key2)) selectedMaterial = TileMaterials.Steel;
		if (Input.IsKeyLabelPressed(Key.Key3)) selectedMaterial = TileMaterials.Glass;
		if (Input.IsKeyLabelPressed(Key.Key4)) selectedMaterial = TileMaterials.Insulation;
        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
				if (grid.Mat[x, y] == null) continue;
                double t = Mathf.Clamp((grid.T[x, y] - 300) / 700, 0.0, 1.0);
                t = Mathf.Sqrt(t);   // makes slight warming easier to see
                var c = Color.FromHsv((float)(0.66 * (1 - t)), 1, 1);
                DrawRect(new Rect2(x * TileSize, y * TileSize, TileSize, TileSize), c);
            }
	var font = ThemeDB.FallbackFont;
	DrawString(font, new Vector2(660, 30), $"Brush: {selectedMaterial?.Name ?? "Vacuum"}");
	if (TryGetMouseTile(out int mx, out int my))
		{
			if (grid.Mat[mx, my] != null)
			{
				DrawString(font, new Vector2(660, 50), $"Tile: {grid.Mat[mx, my].Name}, {grid.T[mx, my]:F1} K");
			}
		}
    }
}