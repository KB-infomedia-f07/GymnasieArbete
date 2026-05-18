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
		if (player.chargeTime == 3)
        {
			player.PlayAnimation(player.attackList[player.currentAttack + 1]);
        }
        else
        {
            player.PlayAnimation(player.attackList[player.currentAttack]);
        }
		
    }

    public override void Exit()
    {
		// GD.Print("exit Attack");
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
