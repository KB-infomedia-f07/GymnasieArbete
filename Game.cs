using Godot;
using System;
using Godot.Collections;

public partial class Game : Node
{
	int points = 0;
	int hiScore = 0;
	[Export]
	ColorRect healthRect;
	[Export]
	RichTextLabel healthText;
	[Export]
	RichTextLabel pointsText;
	[Export]
	RichTextLabel waveText;
	[Export]
	Level level;
	[Export]
	CanvasLayer gameUI;
	[Export]
	CanvasLayer deathUI;
	[Export]
	RichTextLabel achieveText;
	[Export]
	RichTextLabel deathPoints;
	[Export]
	RichTextLabel deathHiScore;
	Vector2 originRectSize;
	float healthPercent;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		originRectSize = healthRect.Size;
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Read);
		var json = new Json();
		// Fetching data
		while (saveFile.GetPosition() < saveFile.GetLength())
		{
			var line = json.Parse(saveFile.GetLine());
			var nodeData = new Dictionary<string, Variant>((Dictionary)json.Data);
			hiScore = (int) nodeData["HiScore"];
		}
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
    {
		points = level.player.points;
		
		// Setting UI
        healthPercent = level.player.health/level.player.healthMax;
		healthRect.Size = new Vector2(originRectSize.X*healthPercent,originRectSize.Y);
		healthText.Text = $"{(int)level.player.health} / {level.player.healthMax}";
		pointsText.Text = $"Points: {points}";
		waveText.Text = $"Wave: {level.spawnPointHandler.wave}";

		// Game over
		if(level.player.health <= 0)
		{
			GetTree().Paused = true;
			gameUI.Visible = false;
			deathUI.Visible = true;
			deathPoints.Text = "Score: " + points.ToString();
			deathHiScore.Text = "High Score: " + hiScore.ToString();
			// High score!!! text
			if(points > hiScore)
			{
				achieveText.Visible = true;
				deathHiScore.Text = "High Score: " + points.ToString();
				Dictionary<string, Variant> data = new()
				{
					{"HiScore", points}
				};
				using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
				saveFile.StoreLine(Json.Stringify(data));
			}
		}
		

    }
	// Reload tree function
	public void OnRestartPressed()
	{
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}
	// Data reset function
	public void OnDataResetPressed()
	{
		Dictionary<string, Variant> data = new()
		{
			{"HiScore", 0}
		};
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
		saveFile.StoreLine(Json.Stringify(data));
	}
}
