using Godot;
using Sim;

public partial class Main : Node2D
{
    public override void _Ready()
    {
        GD.Print(Gas.Pressure(831.47, 293.15, 20.0));
    }
}
