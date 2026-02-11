using Godot;
using System;
using System.Collections.Generic;

public partial class Level : Node2D
{
	List<PackedScene> enemyScenes = new();
	string[] enemyNames;
	Player player;
	Marker2D camPos;
	Vector2 mousePos;
	Vector2 distance;
	[Export]
	ColorRect camBounds;
	Vector2 bottomRightCorner;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		bottomRightCorner = camBounds.Position + camBounds.Size;
		camPos = GetNode<Marker2D>("CamPosition");
		player = GetNode<Player>("Player");
		enemyNames = DirContents("res://GameTiles");
		// Fetching all enemy scenes
		for (int i = 0; i < enemyNames.Length; i++)
		{
			enemyScenes.Add(ResourceLoader.Load<PackedScene>($"res://Enemies/Scenes/{enemyNames[i]}"));
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		// Calculating camera position
		mousePos = GetGlobalMousePosition();
		distance = mousePos - player.GlobalPosition;
		camPos.Position = distance/2 + player.Position;
		// Clamping camera movement
		camPos.Position = new Vector2(
			Math.Clamp(camPos.Position.X, camBounds.Position.X, bottomRightCorner.X), 
			Math.Clamp(camPos.Position.Y, camBounds.Position.Y, bottomRightCorner.Y)
			);
		
		// Locking rotation to direction of movement while running
		if(player.stateMachine.currentState is Run)
        {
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

	// Folder Checking Function
	public string[] DirContents(string path)
	{
		using var dir = DirAccess.Open(path);
		if (dir != null)
		{
			string[] TileList;
			dir.ListDirBegin();
			TileList = dir.GetFiles();
			return TileList;
		}
		else
		{
			GD.Print("No file found");
			return [];
		}
	}
}
