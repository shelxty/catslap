using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class Arrow : Node2D
{
	[Export] public string Action = ""; // input action hits the arrow 
	[Export] public float Speed = 300f; // fall speed in pixels per second 

    public bool WasHit = false; 

    //// Called when the node enters the scene tree for the first time.
    //public override void _Ready()
    //{
    //}

    //// Called every frame. 'delta' is the elapsed time since the previous frame.
    //public override void _Process(double delta)
    //{
    //}

    public override void _PhysicsProcess(double delta)
    {
        Position += Vector2.Down * Speed * (float)delta; // this omves the arrow down 
    }
}
