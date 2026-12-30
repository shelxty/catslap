using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using System.Threading.Tasks;

public partial class Main : Control
{
	[Export] public PackedScene[] ArrowScenes; // 4 arrow scenes 
	[Export] public float[] LaneX = { 200f, 350f, 500f, 650f }; // this is a 1d array of floats (their x-positions)
	//[Export] public float SpawnY = -50f; // this is the spawn y-coordinates for the arrows
	//[Export] public float SpawnInterval = 0.8f; // secs b/w arrows

	// 
	[Export] public string ChartPath = "res://audio/charts/saseendran_full_melody.json"; // the json file 

	[Export] public int Transpose = -8;

	[Export] public string NextLevel = "res://level_2.tscn";

	// [Export] public Vector2 OutlineSize = new Vector2(120, 120);

    private Godot.Collections.Array _songChart; // the notes 
	//
	// asdkljas;dlkfjasldkfjasdlf how does one jsonnnnnnnnnnnn

    // [Export] public AudioStream[] HitSounds; // 5 sounds to cycle thru // nvm this didnt work because it kept cutting off the sounds
    private AudioStreamPlayer _hitSound;
	private AudioStreamPlayer _music; // this plays the music!!!! carol of teh bells!!!! yay!!!!!1
	
	//private int _nextNote = 0; // the next note to spawn 
	private float _targetY; // hit zone height 


	private Area2D _hitZone; // area where hits count (the area2d node in the main scene) 
	//public double _timer = 0; // time since last spawn

	private Dictionary<string, int> lanes = new();

	private CatAnim catAnim; 


	

	// point counter!!!!!!!!!!!!
	private int hits = 0;
	private int misses = 0;
	private int total = 0;
	private string SceneToLoad;
	private Label ScoreLabel; 

	// Called when the node enters the scene tree for the first time.
	public override void _Ready() // this runs once the moment the scene starts bc it's a ready func 
	{
		_hitZone = GetNode<Area2D>("Detector/Area2D"); // this finds the hit zone 
		_hitSound = GetNode<AudioStreamPlayer>("HitSound"); // plays sound each time hit 
		_hitZone.AreaExited += OnArrowExited; // are there any arrows leaving the hit zone 

		_music = GetNode<AudioStreamPlayer>("Music");
		_targetY = GetNode<CollisionShape2D>("Detector/Area2D/CollisionShape2D").GlobalPosition.Y; // this tis the zone height for where arrows can be hit 

		ScoreLabel = GetNode<Label>("Label");

        catAnim = GetNode<CatAnim>("CanvasLayer/Container/CatSpritesheet");

        //// make the dictionary of lanes 
        //// uhhhhhhhhhhh okay so basically turn "left" to 0, "down" to 1, "up" to 2, "right" to 3 
        //for (int i = 0; i < ArrowScenes.Length; i++) // this iterates over the 4 arrow scenes 
        //{
        //	Arrow temp = ArrowScenes[i].Instantiate<Arrow>(); 
        //	lanes[temp.Action] = i;
        //	temp.Free(); 
        //	/* basically how this works: 
        //	 * temp arrow is created (by order of left, down, up, right in arrowscenes, this is left)
        //	 * lanes["left"] is set = 0
        //	 * thus, the dictionary gets {left, 0}
        //	 * and then the temp arrow gets destroyed
        //	 * next one is {down, 1} and so on so forth
        //	 */
        // okay how do i like... font size 2 these comments
        //}

        _music.Finished += UponSongFinished;

		// parse the json file as a C# array 
		var notes = Json.ParseString(FileAccess.GetFileAsString(ChartPath)).AsGodotArray(); // something something i dont understand this

		foreach (Variant entry in notes)
		{
			var note = entry.AsGodotArray(); // for each entry in notes, assign it to note 

			int lane = GD.RandRange(0, ArrowScenes.Length - 1); // basically picking a random lane of them all
			Arrow arrow = ArrowScenes[lane].Instantiate<Arrow>(); // this instantiates an arrow in a random lane 
			// arrow.Layer = 5;
			// the lane ofc is picked in the previous line 

			arrow.HitTime = note[0].AsDouble(); // the first number in the [time, note] pair is here
			arrow.Semitones = note[1].AsInt32(); // the second number in the [time, note] pair is the semitone 
			arrow.TargetY = _targetY;
			arrow.Position = new Vector2(LaneX[lane], 0); // this moves the arrow's position to (x, y) position (lanex[random int], y = 0) (it's their starting height)
			AddChild(arrow); 
			arrow.SetPosition(0);
		}

		_music.Play(); 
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
        //_timer += delta; // add passed time 
        //if (_timer > SpawnInterval)
        //{
        //	_timer = 0; // reset timer to zero 
        //	SpawnArrow(); // self-explanatory
        //} // getting rid of the random generation of arrows after a timer

        bool notesNear = false; // this is to see if we should play which spritesheet animation for cat 

        if (_music.Playing)
		{
			// the song clock is songtime
			double SongTime = _music.GetPlaybackPosition() + AudioServer.GetTimeSinceLastMix() - AudioServer.GetOutputLatency(); 
			
			foreach(Node child in GetChildren()) // check main's children 
			{
				if (child is Arrow arrow)
				{
					arrow.SetPosition(SongTime); // if it's an arrow, set the position up there so that all the arrows spawn in at once

                    // notesnear is only true if the arrow hit time is less than 1 second away, so...
                    if (Mathf.Abs(arrow.HitTime - SongTime) < 1.0)
                    {
                        notesNear = true;
                    }

                } // this way all we have to do is just adjust when they fall 
			}
			catAnim.UpdateAnim(notesNear);

		}

		foreach(string action in new[] {"left", "right", "up", "down" })
		{
			if (Input.IsActionJustPressed(action)) // input map, with "left" "right" etc corresponding to the actual input map
			{
				HitBoxEntered(action); // hit an arrow (or die trying) 
			}
		}
	}

	//private void SpawnArrow(double SongTime)
	//{
	//	//// pick a random lane for the arrow to spawn in 
	//	//// int lane = ArrowScenes[Random.Next(ArrowScenes.Length - 1)]; // choose a random lane from them
	//	//int lane = GD.RandRange(0, ArrowScenes.Length - 1); 

	//	// holy crap this thing is just 90% comments atp 
	//	// commented out the random lane for the arrow to spawn from because 


 //       // var arrowSpawn = ArrowScenes.Instantiate<Arrow>() as Arrow; // yeah i dont think this works LOL
 //       // var arrow1 = ArrowScenes.Instantiate(); // uhhhhh yeah not this either
 //       // what i have to do is just pick a random arrow to spawn in which feels harder than it should be 
 //       Arrow arrowSpawn = ArrowScenes[lane].Instantiate<Arrow>();
		
 //       arrowSpawn.Position = new Vector2(LaneX[lane], SpawnY);
 //       AddChild(arrowSpawn);
		// so arrowscenes is an array at heart (?) so i just need to get the index 

   //     if (arrowSpawn != null)
   //     {
   //         arrowSpawn.Position = new Vector2(LaneX[lane], SpawnY); // how to add position...?
			//// laneX is an array, lane is the position 
   //         AddChild(arrowSpawn);
   //     }
   // }

	//private void HitTest()
	//{
	//	// check if an arrow's hit this space 
	//	if 
	//}

	private void PlayMeow(int semitones)
	{
		var meow = new AudioStreamPlayer();
		meow.Stream = _hitSound.Stream;
		meow.VolumeDb = _hitSound.VolumeDb;

		// okay so according to bing (cough) 
		/* newnoteindex = ((startindex + semitones) mod 12 + 12) mod 12
		 * c = 0, c# = 1, etc. and g = 7, g# = 8
		 * we choose start note G = 7
		 * semitone shift +4 (look at docs for reasoning as to why)
		 * (7 + 4) mod 12 = 11 mod 12 = 11 
		 * index 11 = B 
		 * uhhh
		 * 
		 */
		meow.PitchScale = Mathf.Pow(2f, (semitones + Transpose) / 12f);
		meow.Finished += meow.QueueFree;

		AddChild(meow);
		meow.Play();
		

	}

	private void HitBoxEntered(string action) // im giving up i keep like... asdlkfjavdsflk;j i dont know how to signal in C#
	{ // test if arrow is inside the hitbox rn 
		GD.Print("test");
		foreach (Area2D area in _hitZone.GetOverlappingAreas())
		{
			if (area.GetParent() is Arrow arrow && arrow.Action == action && !arrow.WasHit) // if anything in the area is an arrow
              // getparent() instead of just area is Arrow because the parent node is node2d and arrow connects to node2d but this is referencing the child area2d
            {
				arrow.WasHit = true; // note that arrow instead of arrowSpawn here is because Arrow arrow is defined in the if statement
				hits++;
				UpdateScore();

				//int sound = GD.RandRange(0, HitSounds.Length - 1);
				//_hitSound.Stream = HitSounds[sound];
				// _hitSound.Play(); // play sound if arrow was hit 
				PlayMeow(arrow.Semitones); // replacing the hitsound with meow 
				catAnim.Stomp(); 
				
				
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
			misses++;
			UpdateScore();
            arrow.QueueFree(); // queuefree after reporting 
			
		}
	}

	public void UpdateScore()
	{
		GD.Print("does this work");
		ScoreLabel.Text = $"Hits: {hits} " +
			$"\nMisses: {misses}"; 
	}
	

	private async void UponSongFinished()
	{
        // after song finishes, set cat animation back to tail flick
        catAnim.UpdateAnim(false);

        // what % of hits vs misses 
        // 80% to pass to next stage 
        total = hits + misses;
		float percent = (float)hits / total; 
		if (percent >= 0.8f)
		{
			GD.Print($"Percent: {percent}");
			bool passed = true;
            await Task.Delay(TimeSpan.FromSeconds(3)); // instead of using a timer, this just counts down 3 secs
            GetTree().ChangeSceneToFile(NextLevel);
		}
		else
		{
			GD.Print("You failed :(");
			GetTree().ReloadCurrentScene();
		}
	}
	// after finishing this i realized i didnt distinguish between like... if an arrow was hit or not 
	// boolean...? if it was hit then set something to true, if not then it'll be deleted upon exiting the hitbox eventually regardless

	// okay so there was an error like "expression of type area2d cant be handled by type arrow" 
	// that was because in Arrow.cs, the public partial class wasn't set to : Area2D. it was set to instead : Node2D
}
