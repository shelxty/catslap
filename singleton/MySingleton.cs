using Godot;
using System;

public partial class MySingleton : Node
{
	public static MySingleton Instance;

	public int Gold { get; set; } = 10;

	private int _experience; 
	
	public int Experience
	{
		get => _experience; set
		{
			_experience = 10 * value;
			GD.Print($"Experience: {_experience}");
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (Instance == null) {	Instance = this; }
		else { QueueFree();	}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
