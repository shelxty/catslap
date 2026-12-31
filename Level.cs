// this one should basically therefore be the template for every single level afterwards... hopefully this goes well :fingers_crossed:
// im just going to copy over everything from main.cs and deltee all the commentslkna;dfalksjavdfsabfgxb fhegnf bvb
using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Threading.Tasks;

public partial class Level : Control
{ // now time to comment like ai!!! this is gonna get flagged for ai isn't it 

    // all the adjustable exports in the inspector
    [Export] public string ChartPath = ""; // have the chartpath be filled in in the inspector instead of here
    [Export] public string LevelName = ""; 
    [Export] public string NextLevel = "";


    // stuff regarding the arrows
    [Export] public PackedScene[] ArrowScenes = {
        GD.Load<PackedScene>("res://arrows/up_arrow.tscn"), 
        GD.Load<PackedScene>("res://arrows/down_arrow.tscn"), 
        GD.Load<PackedScene>("res://arrows/left_arrow.tscn"), 
        GD.Load<PackedScene>("res://arrows/right_arrow.tscn")
    }; // lowkey yeah just define them here instead of dragging them into the inspector 
    private Dictionary<string, Sprite2D> ArrowContainers = new();

    [Export] public float[] LaneX = { 200f, 350f, 500f, 650f };

    private Area2D _hitZone;
    private float _targetY; // hit zone height 


    // stuff regarding songs and charts and songcharts and chartpaths
    
    [Export] public int Transpose = -8;

    private Godot.Collections.Array _songChart;
    private AudioStreamPlayer _hitSound;
    private AudioStreamPlayer _music;


    // private Dictionary<string, int> lanes = new();
    private CatAnim catAnim;


    // point counter!!!!!!!!!!!! scores!
    private int hits = 0;
    private int misses = 0;
    private int total = 0;
    private string SceneToLoad;
    private Label ScoreLabel;


    private ResultsScreen ResultsScreen;


    // scoring and combos and stuffs
    [Export] public double PerfectWindow = 0.06;
    [Export] public double GoodWindow = 0.15;
    private double SongTime = 0;
    private float score = 0;
    private float accuracyPoints = 0;
    private int combo = 0;
    private int maxCombo = 0;
    private int perfectHits = 0;
    private int goodHits = 0;
    private int missedHits = 0;
    private int wrongHits = 0;
    private int totalNotes = 0;

    // aldsfja;lsdfjalsdkfj

    // Called when the node enters the scene tree for the first time.
    public override void _Ready() // this runs once the moment the scene starts bc it's a ready func 
    {
        _hitZone = GetNode<Area2D>("Detector/Area2D"); // this finds the hit zone 
        _hitSound = GetNode<AudioStreamPlayer>("HitSound"); // plays sound each time hit 
        _hitZone.AreaExited += OnArrowExited; // are there any arrows leaving the hit zone 
        _targetY = GetNode<CollisionShape2D>("Detector/Area2D/CollisionShape2D").GlobalPosition.Y; // this tis the zone height for where arrows can be hit 

        _music = GetNode<AudioStreamPlayer>("Music");
        _music.Finished += UponSongFinished;

        ScoreLabel = GetNode<Label>("Label");
        catAnim = GetNode<CatAnim>("CanvasLayer/Container/CatSpritesheet");
        ResultsScreen = GetNode<ResultsScreen>("ResultsScreen");

        foreach (string outline in new[] {"up", "down", "left", "right" })
        {
            ArrowContainers[outline] = GetNode<Sprite2D>($"GridContainer/{outline.Capitalize()}Container"); // instead of setting each arrow container individually manually
        }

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
        bool notesNear = false; // this is to see if we should play which spritesheet animation for cat 

        if (_music.Playing)
        {
            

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
        }
        catAnim.UpdateAnim(notesNear); // tail flick returns if no notes are near 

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

    private float Coverage(Arrow arrow) // this returns a value from 0 to 1 
    {
        Sprite2D container = ArrowContainers[arrow.Action];
        Rect2 box = container.GetGlobalTransform() * container.GetRect(); // get the container's rectangle outline
        return box.Intersection(arrow.GetSpriteRect()).Area / box.Area; // the intersection between the area of the arrow's sprite, and the arrowcontainer's sprite
    }

    private void Miss(Arrow arrow) // if an arrow was missed, this is called
    {
        arrow.WasHit = true;
        missedHits++;
        combo = 0;
        UpdateLabel("Missed!");
        arrow.QueueFree(); // get rid of it now!
    }

    private void ScoreHit(string action) // score the hit that was hit, not like "score! team macedonia for the win!" type s**t yk
    {
        // what i have to do is...
        /* - perfect multiplier (3x) & math for it (+1 combo)
         * - good multiplier (1x) & math for it (+1 combo)
         * - miss (resets combo)
         * - wrong press (-1 point, resets combo)
         * i wrote the logic for this in the google doc & will be in the readme too 
         */
        double furthestGap = GoodWindow;
        Arrow target = null;

        foreach (Node child in GetChildren())
        {    
            if (child is Arrow arrow && !arrow.WasHit && arrow.Action == action) // check for the arrows ;;;;;;;;;;;;
            {
                // double gap = Mathf.Abs(arrow.HitTime - SongTime);
                target = arrow; // first arrow is the target arrow 
                break; 
            }
        }
        float coverage;
        if (target == null)
        {
            coverage = 0f;
        }
        else if (target != null)
        {
            coverage = Coverage(target);
        }

        // now for a crap ton of if/else...
        if (coverage <= 0f)
        {
            wrongHits++;
            combo = 0;
            score--;
            UpdateScore("Wrong!");
            return;
        }
        if (coverage < GoodWindow)
        {
            Miss(target);
            return;
        }
        if (coverage >= PerfectWindow) // don't add goodwindow (add it in the else) bc otherwise it'll call both perfect and good lolz
        {
            perfectHits++;
            combo++;
            score += (3f * (1f + 0.5f * (combo - 1))); // score multiplier for combos 
            UpdateScore("Perfect hit!");
        }
        else
        {
            goodHits++;
            combo = 0; // a good hit breaks the combo 
            score += 1f;
            UpdateScore("Good hit!");
        }

        target.WasHit = true; // mark it for arrow.cs
        PlayMeow(target.Semitones); // meow 
        // i should just start commenting like that
        catAnim.Stomp();
        target.QueueFree(); // remove the arrow 
    }

    public void UpdateScore(string judgement)
    {
        GD.Print("does this work");
        ScoreLabel.Text = $"Hits: {hits}" + $"\nMisses: {misses}" + $"\n{judgement}";
    }


    private void UponSongFinished()
    {
        // after song finishes, set cat animation back to tail flick
        catAnim.UpdateAnim(false);

        total = hits + misses;
        int percent = (int)(((float)hits / total) * 100); // hopefully this converts the % to an actual number % instead of a decimal %?
        // deleted archaic percentage count and stuff
        bool passed = percent >= 80 ? true : false;
        GD.Print("Percent: " + percent);

        ResultsScreen.ShowResults(LevelName, passed, percent, NextLevel);

    }
}
