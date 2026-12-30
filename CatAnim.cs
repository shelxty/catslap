using Godot;
using System;

public partial class CatAnim : AnimatedSprite2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Play("idle_tail");
	}

    bool right_step = true;

    public void Stomp()
	{
		Stop();
		if (right_step == true){
            Play("right_stomp");
        }
		else
		{
			Play("left_stomp");
		}
		right_step = !right_step; // alternate between left and right stomp
		
		

	}

	public void UpdateAnim(bool notesNear) // basically changes back to tailflick or doesn't
	{
		// to let a stomp finish out before reverting back to tailflick 
		if (Animation != "idle_tail" && IsPlaying())
		{
			return;
		}

		if (!notesNear) // if there are no notes for at least 1 more second and nothing's currently playing, then play idle tail animation
		{
			if (!IsPlaying())
			{
				Play("idle_tail");
			}
		}
		else if (Animation == "idle_tail") // if notes are soon coming while the tail is still doing its flick
        {
			Stop();
			Animation = right_step ? "right_stomp" : "left_stomp"; // if right step is true, play right_stomp. if right_step is false, play left_stomp
        } 
	}

	//// Called every frame. 'delta' is the elapsed time since the previous frame.
	//public override void _Process(double delta)
	//{
	//}
}
