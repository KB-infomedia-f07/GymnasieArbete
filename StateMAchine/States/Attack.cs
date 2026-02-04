using Godot;
using System;

public partial class Attack : State
{
	[Export]
	Player player;
	Timer attackCD;
	public override void Enter()
    {
		// GD.Print("enter Attack");
		player.Attack();
		player.PlayAnimation("Attack - Fists");
		// player.QueueAnimation("Idle");
		
    }

    public override void Exit()
    {
		// GD.Print("exit Attack");
		player.weaponHolder.weaponBase.disableHurtBox(true);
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
