using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	public List<string> attackList = new();
	public int currentAttack = 0;
	public float Accel = 100.0f;
	public double chargeTime = 0;
	float healthMax = 200;
	public float health = 200;
	public float Limit = 0;
	public float Speed = 0;
	[Export]
	public StateMachine stateMachine;
	AnimationPlayer animationPlayer;
	public Timer regenTimer;
    public override void _Ready()
    {
		regenTimer = GetNode<Timer>("RegenTimer");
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
		currentAttack = 0;
    }

    public override void _PhysicsProcess(double delta)
	{
		// Movement mechanics (WASD or arrow keys)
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
		// Health regen
		if(health < healthMax && regenTimer.IsStopped())
        {
            health += healthMax/30;
        }
		if(health > healthMax)
        {
            health = healthMax;
        }
        // Attack Charge (Spacebar)
        if (Input.IsActionPressed("Charge"))
        {
            chargeTime += delta;
        }
        else
        {
            chargeTime = 0;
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
	// public void Attack()
    // {
    //     attackCD.Start();
	// 	PlayAnimation(attackList[currentAttack]);
    // }
	// Damage function
	public void TakeDamage(int damage)
    {
        health -= damage;
		regenTimer.Start();
    }
	// Stun function
	public void Stun()
    {
        
    }
	// When attack body entered
	public void OnBodyEntered(Node2D Body)
    {
		Random rand = new();
        if(Body is EnemyScript Enemy)
        {
            GD.Print("Hit");
			// Multiplying damage based on charge time
			Enemy.TakeDamage((int)Math.Round(10*Math.Pow(1.2,chargeTime)));


			// Stunning randomly based on attack type
			if(rand.Next(1,4) == 1 && !attackList[currentAttack].Contains("Charged"))
            {
                Enemy.Stun();
            }else if(rand.Next(1,4) != 1)
            {
                Enemy.Stun();
            }
        }
    }


}
