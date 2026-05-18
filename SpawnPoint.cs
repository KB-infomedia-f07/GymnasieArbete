using Godot;
using System;
using System.Collections.Generic;

public partial class SpawnPoint : Marker2D
{
    Random rand = new();
    List<PackedScene> enemyScenes;
    Level level;
    SpawnHandler spawnHandler;
	[Export]
	float weight;
    [Export]
    public Timer timer;
    public float originPoints;
	public float points;
    public int wave = 1;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        // Finding level node
        level = GetParent<SpawnHandler>().GetParent<Level>();
        spawnHandler = GetParent<SpawnHandler>();
        enemyScenes = level.enemyScenes;
    }
    public override void _EnterTree()
    {
		// Placing points according to weight
        originPoints *= weight;
        points = originPoints;
        // GD.Print("pts: "+points);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
    {
        
        // GD.Print("pts: "+points);
    }

	public void SpawnEnemy(PackedScene enemyType)
    {
        // Spawning enemy in random point of a 100px radius circle
		Random rand = new();
        EnemyScript enemy = enemyType.Instantiate<EnemyScript>();
		enemy.GlobalPosition = new Vector2(GlobalPosition.X + rand.Next(-100,100), GlobalPosition.Y + rand.Next(-100,100)); 
		points -= enemy.points;
        level.AddChild(enemy);
    }

    public void OnSpawnTimerTimeout()
    {
        // Spawning enemies if points > 0
        if(points > 0)
        {
            // Selecting random batch of enemies to spawn
            for(int i = 0; i < rand.Next(4); i++)
            {
                if(points > 0)
                {
                    SpawnEnemy(enemyScenes[0]);
                }
                else
                {
                    break;
                }
            } 
            timer.Start(); // Restarting the timer
        }
    }
    // Wave incrementing function
    public void WaveIncrement()
    {
        points = originPoints*((float)Math.Pow(1.4,wave));
        wave++;
        timer.Start();
    }
}
