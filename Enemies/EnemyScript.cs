using Godot;
using System;
using System.Collections;

public partial class EnemyScript : CharacterBody2D
{
	[Export]
	float health;
	[Export]
	int damage;
	[Export]
	string attackType;
	public float Speed = 50.0f;
	public float angularVelocity = (float)(Math.PI)/3;
	public bool wandering = true; // If wandering
	public bool isAttacking = false; // Currently attacking
	public bool canAttack = true; // The posiibility of an attack
	public bool playerInRange = false; // If player is still in range
	float attackSpeed = 3.5f;
	Player player;
	Timer WanderCD;
	Timer AttackCD;
	CollisionShape2D hurtBox;
	AnimationPlayer animationPlayer;
	enum State
	{
		PLAYER_SEEN,
		PLAYER_HIDDEN,
		PLAYER_IN_A_RANGE,
		ATTACKING,
		STUNNED
	}
	State currentState;
	public Vector2 direction;
    public override void _Ready()
    {
		animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		hurtBox = GetNode<Area2D>("DamageArea").GetChild<CollisionShape2D>(0);
		WanderCD = GetNode<Timer>("WanderCD");
		AttackCD = GetNode<Timer>("AttackCD");
		AttackCD.WaitTime = attackSpeed;
		currentState = State.PLAYER_HIDDEN;
		direction = Vector2.Zero;
		var childArr = GetParent().GetChildren();
		foreach(var child in childArr)
        {
            if(child is Player)
            {
				player = (Player)child;
				break;
            }
        }
		hurtBox.Disabled = true;
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		angularVelocity = (float)(MathF.PI/3);
		Speed = 50.0f;
		Vector2 playerDirection = (player.GlobalPosition - GlobalPosition).Normalized();
		//GD.Print(currentState);
		switch (currentState)
		{
			case State.PLAYER_HIDDEN:
                if (!wandering)
                {
					OnWanderCDTimeout();
                }
				Speed = 50;
				break;
			case State.PLAYER_SEEN:
				direction = playerDirection;
				angularVelocity *= 3;
				Speed = 100;
				break;
			case State.PLAYER_IN_A_RANGE:
				direction = playerDirection;
				angularVelocity *= 2;
				Speed = 0;
				if(!isAttacking && canAttack && playerInRange)
                {
                    currentState = State.ATTACKING;
                }
				break;
			case State.ATTACKING:
				angularVelocity /= 2;
				Speed = 0;
                if (!isAttacking)
                {
					isAttacking = true;
					canAttack = false;
					PlayAnimation(attackType);
					AttackCD.Start();
                }
				
				break;
			case State.STUNNED:
				Speed = 0;
				angularVelocity = 0;
				break;
			default:
				currentState = State.PLAYER_HIDDEN;
				break;
		}			

		// Rotating and moving towards direction
		Rotation = Mathf.LerpAngle(Rotation, direction.Angle(), angularVelocity*(float)delta);
		velocity = Speed * direction;
		Velocity = velocity;
		MoveAndSlide();
	}
	public void OnWanderCDTimeout()
    {
		if(currentState == State.PLAYER_HIDDEN){
			wandering = true;
			Random rand = new();
			direction = new Vector2((float)rand.NextDouble()*2-1, (float)rand.NextDouble()*2-1).Normalized();
			WanderCD.WaitTime = rand.Next(1, 5);
			WanderCD.Start(rand.Next(3,7));
		}
    }
	// Attack Cooldown
	public void OnAttackCDTimeout()
	{
		canAttack = true;
		GD.Print("Attack ready");
    }
	public void OnSightEntered(Node2D body)
    {
		if(body is Player)
        {
			wandering = false;
			WanderCD.Stop();
			if(currentState == State.PLAYER_HIDDEN)
			{
				GD.Print("Player Found");
				currentState = State.PLAYER_SEEN;
			}
        }
    }
	public void OnSightExited(Node2D body)
	{
		if(body is Player)
        {
			GD.Print("Player Hidden");
			currentState = State.PLAYER_HIDDEN; 
        }
	}
	public void OnAttackAreaEntered(Node2D body)
	{
		if(body is Player)
        {
			playerInRange = true;
			currentState = State.PLAYER_IN_A_RANGE;
			GD.Print("Player in range");
		}
	}
	public void OnAttackAreaExited(Node2D body)
    {
		if(body is Player)
        {
			playerInRange = false;
			GD.Print("Player out of range");
			isAttacking = false;
			currentState = State.PLAYER_SEEN;
		}
    }

	public void OnHurtAreaEntered(Node2D body)
    {
        if(body is Player player)
        {
            player.TakeDamage(damage);
        }
    }
	// Animation playing function
	public void PlayAnimation(string aName)
    {
        if(animationPlayer != null && animationPlayer.HasAnimation(aName))
        {
            animationPlayer?.Play(aName);
        }
        else
        {
            GD.PushWarning($"Animation {aName} not found");
        }
    }
	public void OnAnimationFinished(string aName)
    {
		// Attack animation
        if (attackType != null && aName == attackType)
        {
			isAttacking = false;
            switch (playerInRange)
            {
                case true:
					currentState = State.PLAYER_IN_A_RANGE;
				break;
				default:
					currentState = State.PLAYER_SEEN;
				break;
            }
			
			//PlayAnimation("Idle");
        }
    }
	public void TakeDamage(int damage)
    {
        health -= damage;
		GD.Print($"D:{damage}, H:{health}");
		if(health <= 0)
        {
            QueueFree();
        }
    }
	public void Stun()
    {
        currentState = State.STUNNED;
    }
}
