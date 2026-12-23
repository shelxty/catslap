using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class TitleScreen : Control
{
	[Export] public int Health; 

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Hide();
		Show();

		MySingleton.Instance.Experience = 1; // you can't call MySingleton.Experience so you have to go .instance.experience to access it 
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
    }

	public void IncreaseHealth(int amount = 0)
	{
		if (amount == 0)
		{
            Health++;
        }
		else
		{
			Health += amount; 
		}
		
	}
}
