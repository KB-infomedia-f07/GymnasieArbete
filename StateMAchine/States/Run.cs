using Godot;
using System;

public partial class Run : State
{
	[Export]
	Player player;
	public Vector2 direction;
	public override void Enter()
	{
		// Play running animation
		player.PlayAnimation("Run");
		player.Limit = 500;
    }

    public override void Exit()
    {
    }

	public override void PhysicsUpdate(double delta)
	{
		// Calculating velocity
		var velocity = new Vector2();
		direction = Input.GetVector("Left", "Right", "Up", "Down");
		velocity = direction * player.Speed;
		player.Velocity = velocity;
		player.MoveAndSlide();
    }


	public override void Update(double delta)
	{
		if (!Input.IsActionPressed("Sprint"))
		{
			EmitSignal(State.SignalName.Transitioned, this, "Walk");
		}
		if (Input.IsActionJustPressed("Attack"))
		{
			EmitSignal(State.SignalName.Transitioned, this, "Attack");
		}
		if (Input.IsActionJustPressed("Dash"))
		{
			if (!player.dashTimer.IsStopped())
			{
				
				EmitSignal(State.SignalName.Transitioned, this, "Dash");
			}
			else
			{
				player.dashTimer.Start();
			}
		}
    }

}
