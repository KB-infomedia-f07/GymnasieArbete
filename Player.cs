using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
	public List<string> attackList = new();
	public int currentAttack = 0;
	public int points = 0;
	public float Accel = 100.0f;
	public double chargeTime = 0;
	[Export]
	public float healthMax;
	public float health;
	public float Limit = 0;
	public float Speed = 0;
	[Export]
	public StateMachine stateMachine;
	AnimationPlayer animationPlayer;
	public Timer regenTimer;
	Timer regenTicker;
	public Timer dashTimer;
    public override void _Ready()
    {
		dashTimer = GetNode<Timer>("DashTimer");
		regenTicker = GetNode<Timer>("RegenTicker");
		regenTimer = GetNode<Timer>("RegenCDTimer");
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
			currentAttack ++;
        }
		currentAttack = 0;
		health = healthMax;
    }

    public override void  _PhysicsProcess(double delta)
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
		if(health < healthMax && regenTimer.IsStopped() && regenTicker.IsStopped())
        {
            health += (float)Math.Round(healthMax/3)/10;
			regenTicker.Start();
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
	// Animation queuing function
	public void QueueAnimation(string aName)
    {
        if(animationPlayer != null)
        {
            animationPlayer.Queue(aName);
        }
    }
	// Damage function
	public void TakeDamage(int damage)
    {
        health -= damage;
		regenTimer.Start();
    }
	// Stun function
	public void Stun()
    {
        // STUN
    }
	// When attack body entered
	public void OnBodyEntered(Node2D Body)
    {
		Random rand = new();
        if(Body is EnemyScript Enemy)
        {
			// Multiplying damage based on charge time
			Enemy.TakeDamage((int)Math.Round(10*Math.Pow(1.2,chargeTime)));
			if(Enemy.health <= 0)
            {
                points += Enemy.points;
            }


			// Stunning randomly based on attack type
			if(rand.Next(1,4) == 1 && !attackList[currentAttack].Contains("Charged"))
            {
                Enemy.Stun();
            }else if(rand.Next(1,4) != 1)
            {
                Enemy.Stun();
            }
        }
		// Halts regen in combat
		regenTimer.Start();
    }


}
