using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class Arrow : Node2D
{
	[Export] public string Action = ""; // input action hits the arrow 
	[Export] public float Speed = 300f; // fall speed in pixels per second 

    // when i add songs in it loads in chart.json and starts the song 
    // every tick works out the current song time 
    /* 
     * 
     * the arrow's height should be TargetY - ((time left until its beat) * (Speed)) 
     * 
    */
    // 
    // the arrow should only spawn in once it'll be able to be hit by the time that the beat gets there ifykwim

    public bool WasHit = false;
    public double HitTime; // time it should be hit 
    public float TargetY; // height of the hit zone 

    public int Semitones; // the note's pitch 

    public void SetPosition(double songTime)
    {
        float y = TargetY - (float)(HitTime - songTime) * Speed; // 
        Position = new Vector2(Position.X, y); 
    }

    public Rect2 GetSpriteRect() // gets the rectangle for the arrow so that we can calculate how much coverage the arrow has on its container
    {
        foreach (Node child in GetChildren())
        {
            if (child is Sprite2D sprite)
            {
                return sprite.GetGlobalTransform() * sprite.GetRect();
            }
            return new Rect2(); 
        }
    }

    //// Called when the node enters the scene tree for the first time.
    //public override void _Ready()
    //{
    //}

    //// Called every frame. 'delta' is the elapsed time since the previous frame.
    //public override void _Process(double delta)
    //{
    //}

    //public override void _PhysicsProcess(double delta)
    //{
    //    Position += Vector2.Down * Speed * (float)delta; // this omves the arrow down 
    //}
    // okay so there's a LOT of comments here but the _PhysicsProcess was removed because im actually adding in songs now 
    // so that means that i can't just have random arrows falling at random times ykyk
}
