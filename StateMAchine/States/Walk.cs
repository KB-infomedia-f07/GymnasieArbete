using Godot;
using System;

public partial class Walk : State
{
	[Export]
	Player player;
	public override void Enter()
    {
		player.Limit = 300;
		// GD.Print("enter Walk");
    }

    public override void Exit()
    {
		// GD.Print("exit Walk");
    }

	public override void PhysicsUpdate(double delta)
	{
		var direction = Input.GetVector("Left", "Right", "Up", "Down");
		Vector2 velocity = direction * player.Speed;
		player.Velocity = velocity;
		player.MoveAndSlide();
    }

	public override void Update(double delta)
	{
		if(player.Velocity.Length() == 0)
        {
			EmitSignal(State.SignalName.Transitioned, this, "Idle");
        }
		else if (Input.IsActionPressed("Sprint"))
		{
			EmitSignal(State.SignalName.Transitioned, this, "Run");
		}
		else if (Input.IsActionPressed("Attack"))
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
