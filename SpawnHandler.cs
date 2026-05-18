using Godot;
using System;
using System.Linq;

public partial class SpawnHandler : Node2D
{
	[Export]
	Level level;
	public int wave = 1;
	bool spawnersPaused = false;
	[Export]
	int enemyPoints;
	public SpawnPoint[] spawns;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
    }
	// Fetching all spawns
    public override void _EnterTree()
    {
		spawns = new SpawnPoint[GetChildCount()];
		int i = 0;
		foreach(Node child in GetChildren())
        {
			if(child is SpawnPoint spawn)
            {
                spawns[i] = spawn;
            }
			// Distributing points to different spawnpoints
            spawns[i].originPoints = 10*(float)Math.Round((double)(enemyPoints/(10*GetChildCount()))); // Rounding to nearest 10
			
			
			i++;
		}
    }


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
    {
		
		spawnersPaused = true;
		foreach(SpawnPoint spawner in spawns)
		{
			// Check if spawners paused
            if (!spawner.timer.IsStopped())
            {
                spawnersPaused = false;
				break;
            }
		}
		foreach(Node node in level.GetChildren())
        {
			// Check if any enemies left
            if(node is EnemyScript)
            {
                break;
            }
			if(node == level.GetChildren().Last() && spawnersPaused)
            {
				// Incrementing wave
				foreach(SpawnPoint spawner in spawns)
				{
					spawner.WaveIncrement();
				}
				spawnersPaused = false;
				wave ++;
            }
        }
    }
	public void noMoreEnemies()
    {
        
    }

}
