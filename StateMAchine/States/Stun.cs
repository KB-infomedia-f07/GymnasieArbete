using Godot;
using System;

public partial class Stun : State
{
	[Export]
	Player player;
	public override void Enter()
    {
		GD.Print("Stun");
		player.Attack();
		player.PlayAnimation("Stun");
		// player.QueueAnimation("Idle");
		
    }

    public override void Exit()
    {
		GD.Print("Not Stun");
    }

	public override void PhysicsUpdate(double delta)
    {
        
    }

	public override void Update(double delta)
    {
        
    }
	public void OnAttackFinished(string aName)
    {
		player.PlayAnimation("Idle");
        EmitSignal(State.SignalName.Transitioned, this, "Idle");
    }
}
