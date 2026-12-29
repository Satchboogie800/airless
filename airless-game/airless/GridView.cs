using Godot;
using Sim;
using System.Collections.Generic;
public partial class GridView : Node2D
{
    const int TileSize = 10;
	Atmosphere air;
    HeatGrid grid = new(64, 64);
	TileMaterial selectedMaterial = TileMaterials.Copper;
	

    bool TryGetMouseTile(out int x, out int y)
    {
        Vector2 pos = GetLocalMousePosition();
        x = Mathf.FloorToInt(pos.X / TileSize);
        y = Mathf.FloorToInt(pos.Y / TileSize);
        return x >= 0 && x < grid.Width && y >= 0 && y < grid.Height;
    }
	const int Border = 1;

	static readonly Dictionary<TileMaterial, Color> borderColors = new()
	{
		{ TileMaterials.Copper, Colors.Orange },
		{ TileMaterials.Steel, Colors.Gray },
		{ TileMaterials.Glass, Colors.White },
		{ TileMaterials.Insulation, Colors.Black },
	};

    public override void _Ready()
    {
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
                grid.Mat[x, y] = null;  // vacuum
                grid.T[x, y] = 300;
            }
		air = new Atmosphere(grid);
    }

    public override void _PhysicsProcess(double delta)
    {
        for (int i = 0; i < 10; i++)
        {
            grid.Step(0.1);
        }
		if (Input.IsMouseButtonPressed(MouseButton.Left))
		{
			if (TryGetMouseTile(out int x, out int y))
			{
				if (selectedMaterial != null && grid.Mat[x, y] == null) grid.T[x, y] = 300;   // new tile starts at ambient)
				grid.Mat[x, y] = selectedMaterial;
				air.Rebuild(grid);
			}
		}
		if (Input.IsKeyLabelPressed(Key.K))
		{
			for (int x = 0; x < grid.Width; x++)
				for (int y = 0; y < grid.Height; y++)
				{
					grid.Mat[x, y] = TileMaterials.Copper;
					grid.T[x, y] = 300;
				}
		}
		if (Input.IsMouseButtonPressed(MouseButton.Right))
		{
			if (TryGetMouseTile(out int x, out int y))
			{
				if (grid.Mat[x, y] != null) grid.T[x, y] = 130000;
			}
		}
		if (Input.IsKeyLabelPressed(Key.F)){
			if (TryGetMouseTile(out int x, out int y) && air.Id[x,y] > 0)
			{
				var room = air.Rooms[air.Id[x,y]];
				room.O2 += 0.0873 * room.Volume;   // 0.0873 mol/m³ = 1% of normal air
				room.N2 += 0.3284 * room.Volume;   // 0.3284 mol/m³ = 4% of normal air
			}
			{
							}
		}

		if (Input.IsKeyLabelPressed(Key.Key1)) selectedMaterial = TileMaterials.Copper;
		if (Input.IsKeyLabelPressed(Key.Key2)) selectedMaterial = TileMaterials.Steel;
		if (Input.IsKeyLabelPressed(Key.Key3)) selectedMaterial = TileMaterials.Glass;
		if (Input.IsKeyLabelPressed(Key.Key4)) selectedMaterial = TileMaterials.Insulation;
		if (Input.IsKeyLabelPressed(Key.Key5)) selectedMaterial = null;
        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
				if (grid.Mat[x, y] == null)
				{
					if (air.Id[x,y] > 0)
					{
						var roomcolor = Color.FromHsv((air.Id[x,y] * 0.15f)% 1f, 0.4f, 0.4f);
						DrawRect(new Rect2(x * TileSize, y * TileSize, TileSize, TileSize), roomcolor);
					}
					
					continue;
				} 
                double t = Mathf.Clamp((grid.T[x, y] - 300) / 700, 0.0, 1.0);
                t = Mathf.Sqrt(t);   // makes slight warming easier to see
                var c = Color.FromHsv((float)(0.66 * (1 - t)), 1, 1);
				var outer = new Rect2(x * TileSize, y * TileSize, TileSize, TileSize);
				DrawRect(outer, borderColors[grid.Mat[x, y]]);
				DrawRect(outer.Grow(-Border), c);
			}
	var font = ThemeDB.FallbackFont;
	DrawString(font, new Vector2(660, 30), $"Brush: {selectedMaterial?.Name ?? "Vacuum"}");
	if (TryGetMouseTile(out int mx, out int my))
		{
			if (grid.Mat[mx, my] != null)
			{
				DrawString(font, new Vector2(660, 50), $"Tile: {grid.Mat[mx, my].Name}, {grid.T[mx, my]:F1} K");
			}
			if (air.Id[mx, my] > 0)
			{
				var room = air.Rooms[air.Id[mx, my]];
				DrawString(font, new Vector2(660, 70), $"Room {air.Id[mx, my]}: {room.Volume:F1} m³, {room.Pressure:F1} Pa");
			}
		}
    }
}