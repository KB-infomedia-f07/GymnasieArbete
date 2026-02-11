using Godot;
using System;
using System.Linq;

public partial class SpawnHandler : Node2D
{
	[Export]
	int enemyPoints;
	SpawnPoint[] spawns;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
		// Fetching all spawns
        spawns = (SpawnPoint[])GetChildren().ToArray();
		foreach(SpawnPoint spawn in spawns)
        {
			// Distributing points to different spawnpoints
            spawn.points = 10*(float)Math.Round((double)(enemyPoints/(10*spawns.Length))); // Rounding to nearest 10
        }
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
