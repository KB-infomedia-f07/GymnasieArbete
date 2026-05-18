using Godot;
using System;

public partial class Idle : State
{
	[Export]
	Player player;
	public override void Enter()
    {
		// GD.Print("enter Idle");
    }

    public override void Exit()
    {
		// GD.Print("exit Idle");
    }

	public override void PhysicsUpdate(double delta)
    {
        
    }

	public override void Update(double delta)
	{
    if(Input.IsActionPressed("Move"))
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
