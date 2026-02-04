using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	public List<string> attackList = new();
	public int currentAttack = 0;
	public float Accel = 100.0f;
	public float Limit = 0;
	public float Speed = 0;
	[Export]
	public WeaponHolder weaponHolder;
	[Export]
	public StateMachine stateMachine;
	Timer attackCD;
	AnimationPlayer animationPlayer;
    public override void _Ready()
    {
        attackCD = GetNode<Timer>("AttackCD");
		animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		foreach(string anim in animationPlayer.GetAnimationList())
        {
            if (anim.Contains("Attack"))
            {
                attackList.Add(anim); // Collecting all attack animations
            }
        }
		foreach(string str in attackList)
        {
            GD.Print($"{str}:{currentAttack}");
			currentAttack ++;
        }
    }

    public override void _PhysicsProcess(double delta)
	{
		// Movement mechanics
		if (Input.IsActionPressed("Move"))
		{
			// Speed dampening
			Speed += (float)(Accel * 10 * delta);
			if (Speed > Limit)
			{
				Speed = Limit;
			}
		}
		else
		{
			// Speed dampening
			Speed -= (float)(Accel * 20 * delta);
			if (Speed < 0)
			{
				Speed = 0;
			}
		}
    }
	// Animation playing function
	public void PlayAnimation(string aName)
	{
		if (animationPlayer != null)
		{
			animationPlayer.Play(aName);
		}
	}
	public void QueueAnimation(string aName)
    {
        if(animationPlayer != null)
        {
            animationPlayer.Queue(aName);
        }
    }
	// Attack function
	public void Attack()
    {
        attackCD.Start();
		PlayAnimation(attackList[currentAttack]);
    }
	// Damage function
	public void TakeDamage(int damage)
    {
        
    }
	// Stun function
	public void Stun()
    {
        
    }
	public void OnAttackCDTimeout()
    {
        
    }


}
