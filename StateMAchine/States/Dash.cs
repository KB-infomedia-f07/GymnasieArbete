using Godot;
using System;

public partial class Dash : State
{
	[Export]
	Player player;
	int maxLength = 200;
	public override void Enter()
    {
		// GD.Print("enter Dash");
		var distance =  ((Level)player.GetParent()).getDirectionVector();
		if(distance.Length() > maxLength)
        {
            distance = distance.Normalized()*maxLength;
        }
		player.Position += distance;
		
    }

    public override void Exit()
    {
		// GD.Print("exit Dash");
    }

	public override void PhysicsUpdate(double delta)
    {
        EmitSignal(State.SignalName.Transitioned, this, "Idle");
    }

	public override void Update(double delta)
	{
  	}
}
