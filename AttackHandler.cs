using Godot;
using System;

public partial class AttackHandler : Area2D
{
	CollisionShape2D hurtBox;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
    {
        hurtBox = GetChild<CollisionShape2D>(0);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void disableHurtBox(bool disabled)
    {
        hurtBox.Disabled = disabled;
    }
	public void OnBodyEntered(Node2D Body)
    {
		Random rand = new();
        if(Body is EnemyScript Enemy)
        {
            GD.Print("Hit");
			Enemy.TakeDamage(10);
			// if(rand.Next(1,4) == 1)
            // {
            //     Enemy.Stun();
            // }
        }
    }
	
}
