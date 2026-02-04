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
		player.PlayAnimation("Idle");
		player.Limit = 500;
		GD.Print("enter Run");
    }

    public override void Exit()
    {
		GD.Print("exit Run");
    }

	public override void PhysicsUpdate(double delta)
	{
		// Calculating velocity
		var velocity = new Vector2();
		direction = Input.GetVector("Left", "Right", "Up", "Down");
		velocity = direction * player.Speed;
		player.Velocity = velocity;
		player.MoveAndSlide();
		if (!Input.IsActionPressed("Sprint"))
		{
			EmitSignal(State.SignalName.Transitioned, this, "Walk");
		}
    }


	public override void Update(double delta)
	{
		if (!Input.IsActionPressed("Sprint"))
		{
			EmitSignal(State.SignalName.Transitioned, this, "Walk");
		}
    }

}
