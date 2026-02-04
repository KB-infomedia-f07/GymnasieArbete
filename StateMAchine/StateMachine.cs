using Godot;
using System;
using Godot.Collections;

public partial class StateMachine : Node
{
	// Statemachine makes animations simpler for future creation
	[Export]
	State initialState;
	public State currentState;
	Dictionary states = new();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		foreach (var child in GetChildren())
		{
			if (child is State childState)
			{
				states[childState.Name.ToString().ToLower()] = childState;
				childState.Transitioned += OnChildTransition;

			}
		}

		if (initialState != null)
		{
			initialState.Enter();
			currentState = initialState;
		}
	}

	public void OnChildTransition(State exitingState, string newStateName)
	{
		if (exitingState != currentState)
		{
			return;
		}

		State newState = (State)states[newStateName.ToLower()];
		if (newState == null)
		{
			return;
		}
		if (currentState != null)
		{
			currentState.Exit();
		}
		newState.Enter();
		currentState = newState;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (currentState != null)
		{
			currentState.Update(delta);
		}
	}

    public override void _PhysicsProcess(double delta)
    {
		if (currentState != null)
		{
			currentState.PhysicsUpdate(delta);
		}
    }

}
