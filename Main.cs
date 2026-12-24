using Godot;
using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

public partial class Main : Control
{
	[Export] public PackedScene[] ArrowScenes; // 4 arrow scenes 
	[Export] public float[] LaneX = { 300f, 400f, 500f, 600f }; // this is a 1d array of floats (their x-positions)
	[Export] public float SpawnY = -50f; // this is the spawn y-coordinates for the arrows
	[Export] public float SpawnInterval = 0.8f; // secs b/w arrows

	// [Export] public AudioStream[] HitSounds; // 5 sounds to cycle thru // nvm this didnt work because it kept cutting off the sounds
	private AudioStreamPlayer _hitSound;

	private Area2D _hitZone; // area where hits count (the area2d node in the main scene) 
	public double _timer = 0; // time since last spawn

	// Called when the node enters the scene tree for the first time.
	public override void _Ready() // this runs once the moment the scene starts bc it's a ready func 
	{
		_hitZone = GetNode<Area2D>("Detector/Area2D"); // this finds the hit zone 
		_hitSound = GetNode<AudioStreamPlayer>("HitSound"); // plays sound each time hit 
		_hitZone.AreaExited += OnArrowExited; // are there any arrows leaving the hit zone 
	}

	//// Called every frame. 'delta' is the elapsed time since the previous frame.
	//public override void _Process(double delta)
	//{
	//}

	// basically what i have to do: 
	// - spawner (when time passes interval, create random arrow in its lane)
	// - hit detect (check which arrows are in the hit zone and remove the matching one when an action is pressed)
	// - if an arrow leaves the hit zone w/o being hit, it's missed 

	public override void _PhysicsProcess(double delta)
	{
		_timer += delta; // add passed time 
		if (_timer > SpawnInterval)
		{
			_timer = 0; // reset timer to zero 
			SpawnArrow(); // self-explanatory
		}

		foreach(string action in new[] {"left", "right", "up", "down" })
		{
			if (Input.IsActionJustPressed(action)) // input map, with "left" "right" etc corresponding to the actual input map
			{
				HitBoxEntered(action); // hit an arrow (or die trying) 
			}
		}
	}

	private void SpawnArrow()
	{



		// pick a random lane for the arrow to spawn in 
		// int lane = ArrowScenes[Random.Next(ArrowScenes.Length - 1)]; // choose a random lane from them
		int lane = GD.RandRange(0, ArrowScenes.Length - 1); 

        // var arrowSpawn = ArrowScenes.Instantiate<Arrow>() as Arrow; // yeah i dont think this works LOL
        // var arrow1 = ArrowScenes.Instantiate(); // uhhhhh yeah not this either
        // what i have to do is just pick a random arrow to spawn in which feels harder than it should be 
        Arrow arrowSpawn = ArrowScenes[lane].Instantiate<Arrow>();
		
        arrowSpawn.Position = new Vector2(LaneX[lane], SpawnY);
        AddChild(arrowSpawn);
		// so arrowscenes is an array at heart (?) so i just need to get the index 

   //     if (arrowSpawn != null)
   //     {
   //         arrowSpawn.Position = new Vector2(LaneX[lane], SpawnY); // how to add position...?
			//// laneX is an array, lane is the position 
   //         AddChild(arrowSpawn);
   //     }
    }

	//private void HitTest()
	//{
	//	// check if an arrow's hit this space 
	//	if 
	//}

	private void HitBoxEntered(string action) // im giving up i keep like... asdlkfjavdsflk;j i dont know how to signal in C#
	{ // test if arrow is inside the hitbox rn 
		GD.Print("test");
		foreach (Area2D area in _hitZone.GetOverlappingAreas())
		{
			if (area.GetParent() is Arrow arrow && arrow.Action == action && !arrow.WasHit) // if anything in the area is an arrow
              // getparent() instead of just area is Arrow because the parent node is node2d and arrow connects to node2d but this is referencing the child area2d
            {
				arrow.WasHit = true; // note that arrow instead of arrowSpawn here is because Arrow arrow is defined in the if statement

				//int sound = GD.RandRange(0, HitSounds.Length - 1);
				//_hitSound.Stream = HitSounds[sound];
				_hitSound.Play(); // play sound if arrow was hit 
				
				
				GD.Print("Arrow was hit: " + action); // output that an arrow was hit 
				arrow.QueueFree(); // and then remove the arrow from the scene 
				return; // im realizing so much of C# in godot is just like... same as gdscript
			} // like queue_free() is just QueueFree() yk 
			
		}
        GD.Print("Nothing was hit: " + action);
    }

	public void OnArrowExited(Area2D area) // this one is for if the arrow left the hitbox w/o being hit (so it was missed) 
	{
		if (area.GetParent() is Arrow arrow && !arrow.WasHit) // check if hte area2d param is an arrow 
		{
            GD.Print("Miss: " + arrow.Action);
            arrow.QueueFree(); // queuefree after reporting 
			
		}
	}
	
	// after finishing this i realized i didnt distinguish between like... if an arrow was hit or not 
	// boolean...? if it was hit then set something to true, if not then it'll be deleted upon exiting the hitbox eventually regardless

	// okay so there was an error like "expression of type area2d cant be handled by type arrow" 
	// that was because in Arrow.cs, the public partial class wasn't set to : Area2D. it was set to instead : Node2D
}
