using Godot;
using System;
using Godot.Collections;

public partial class Game : Node
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
			// Dictionary<string, Variant> data = new()
			// {
			// 	{"PosX", player.Position.X},
			// 	{"PosY", player.Position.Y}
			// };
			// using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
			// saveFile.StoreLine(Json.Stringify(data));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
