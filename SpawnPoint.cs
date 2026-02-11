using Godot;
using System;

public partial class SpawnPoint : Marker2D
{
	[Export]
	float weight;
	public float points;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
		// Placing points according to weight
		points *= weight;
		// Spawning enemies
        while(points > 0)
        {
            if(points - 10< 0)
            {
				points -= 10;
                break;
            }
			else if(points - 10== 0){
                points -= 10;
				break;
            }
            else
            {
                break;
            }
        }
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
    {
        
    }

	public void SpawnEnemy(PackedScene enemyType)
    {
		Random rand = new();
        EnemyScript enemy = enemyType.Instantiate<EnemyScript>();
		enemy.Position = new Vector2(rand.Next(-200,200),rand.Next(-200,200)); 
		points -= enemy.points;
    }
	// public int CheckPoints(PackedScene enemyType, enemy)
    // {
    //     return(enemyType);
    // }
}
