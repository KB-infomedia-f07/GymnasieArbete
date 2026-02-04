using Godot;
using System;

public partial class WeaponHolder : Node2D
{
	public AttackHandler weaponBase;
	[Export]
	Marker2D marker2D;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        weaponBase = GetChild<AttackHandler>(1);
		weaponBase.GlobalPosition = marker2D.GlobalPosition;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
