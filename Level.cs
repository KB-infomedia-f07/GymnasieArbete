using Godot;
using System;

public partial class Level : Node2D
{
	Player player;
	Marker2D camPos;
	Vector2 mousePos;
	Vector2 distance;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		camPos = GetNode<Marker2D>("CamPosition");
		player = GetNode<Player>("Player");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Calculating camera position
		mousePos = GetGlobalMousePosition();
		distance = (mousePos - player.GlobalPosition);
		camPos.Position = distance/2 + player.Position;
		
		if(player.stateMachine.currentState is Run)
        {
			// Locking rotation to direction of movement
            player.Rotation = player.stateMachine.GetNode<Run>("Run").direction.Angle();
        }
		// Checking if attacking
		else if(player.stateMachine.currentState is not Attack)
		{
			// Pointing player towards mouse
			var angle = distance.Angle();
			player.Rotation = angle;
        }
	}
}
