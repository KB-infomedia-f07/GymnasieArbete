using Godot;
using System;

public partial class EnemyScript : CharacterBody2D
{
	[Export]
	float health;
	[Export]
	int damage;
	public float Speed = 50.0f;
	public float angularVelocity = (float)(Math.PI)/3;
	public bool wandering = true;
	public bool isAttacking = false;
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
				break;
			case State.PLAYER_SEEN:
				direction = playerDirection;
				break;
			case State.PLAYER_IN_A_RANGE:
				direction = playerDirection;
				angularVelocity *= 2;
				Speed = 0;
				break;
			case State.ATTACKING:
				angularVelocity = 0;
				Speed = 0;
                if (!isAttacking)
                {
					isAttacking = true;
					PlayAnimation("Attack - Fists");
					AttackCD.Start();
					hurtBox.Disabled = false;   
                }
				isAttacking = false;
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
			Speed = 25.0f;
			WanderCD.WaitTime = rand.Next(1, 5);
			WanderCD.Start(rand.Next(3,7));
		}
    }
	public void OnAttackCDTimeout()
	{
		GD.Print("ACD timeout");
		GD.Print("Enter Attacking");
		isAttacking = true;
		currentState = State.ATTACKING;
    }
	public void OnSightEntered(Node2D body)
    {
		if(body is Player)
        {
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
			OnAttackCDTimeout();
			GD.Print("Player in range");
			// currentState = State.PLAYER_IN_A_RANGE;
		}
	}
	public void OnAttackAreaExited(Node2D body)
    {
		if(body is Player)
        {
			GD.Print("Player out of range");
			currentState = State.PLAYER_SEEN;
			AttackCD.Stop();
		}
    }

	public void OnHurtAreaEntered(Node2D body)
    {
        if(body is Player player)
        {
            player.TakeDamage(damage);
        }
    }

	public void PlayAnimation(string aName)
    {
        if(animationPlayer != null)
        {
            animationPlayer.Play(aName);
        }
    }
	// Switching off attack
	public void OnAnimationFinished(string aName)
    {
		isAttacking = false;
		hurtBox.Disabled = true;
		currentState = State.PLAYER_IN_A_RANGE;
        //PlayAnimation("Idle");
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
