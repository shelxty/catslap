// im just going to copy over everything from main.cs and deltee all the commentslkna;dfalksjavdfsabfgxb fhegnf bvb
using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using System.Threading.Tasks;

public partial class Level2 : Control
{
    [Export] public PackedScene[] ArrowScenes; // 4 arrow scenes 
    [Export] public float[] LaneX = { 200f, 350f, 500f, 650f }; // this is a 1d array of floats (their x-positions)
                                                                //[Export] public float SpawnY = -50f; // this is the spawn y-coordinates for the arrows
                                                                //[Export] public float SpawnInterval = 0.8f; // secs b/w arrows

    // 
    [Export] public string ChartPath = "res://audio/charts/minuet_full_melody.json"; // the json file 

    [Export] public int Transpose = 0;

    [Export] public string NextLevel = "res://titlescreen.tscn";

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

        _music.Finished += UponSongFinished;

        // parse the json file as a C# array 
        var notes = Json.ParseString(FileAccess.GetFileAsString(ChartPath)).AsGodotArray(); // something something i dont understand this

        foreach (Variant entry in notes)
        {
            var note = entry.AsGodotArray(); // for each entry in notes, assign it to note 

            int lane = GD.RandRange(0, ArrowScenes.Length - 1); // basically picking a random lane of them all
            Arrow arrow = ArrowScenes[lane].Instantiate<Arrow>(); // this instantiates an arrow in a random lane 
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

    public override void _PhysicsProcess(double delta)
    {
        if (_music.Playing)
        {
            bool notesNear = false; // this is to see if we should play which spritesheet animation for cat 

            // the song clock is songtime
            double SongTime = _music.GetPlaybackPosition() + AudioServer.GetTimeSinceLastMix() - AudioServer.GetOutputLatency();

            foreach (Node child in GetChildren()) // check main's children 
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

        foreach (string action in new[] { "left", "right", "up", "down" })
        {
            if (Input.IsActionJustPressed(action)) // input map, with "left" "right" etc corresponding to the actual input map
            {
                HitBoxEntered(action); // hit an arrow (or die trying) 
            }
        }
    }
    private void PlayMeow(int semitones)
    {
        var meow = new AudioStreamPlayer();
        meow.Stream = _hitSound.Stream;
        meow.VolumeDb = _hitSound.VolumeDb;

        meow.PitchScale = Mathf.Pow(2f, (semitones + Transpose) / 12f);
        meow.Finished += meow.QueueFree;

        AddChild(meow);
        meow.Play();
        // catAnim.Stomp();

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
}
