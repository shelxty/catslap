using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class TitleScreen : Control
{
    // [Export] public int Health; 
    //public Button StartButton;
    //public Button FAQButton;
    //public Button QuitButton; 
    // var FAQ_BG = GetNode<TextureRect>("CanvasLayer/Panel/FAQBG");
	private TextureRect faq_bg; 

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        faq_bg = GetNode<TextureRect>("CanvasLayer/Panel/FAQBG2");
        faq_bg.Visible = false; 

		// the buttons
		var StartButton = GetNode<TextureButton>("CanvasLayer/Panel/VBoxContainer/StartButton");
		StartButton.Pressed += OnButtonPressed;

		var FAQButton = GetNode<TextureButton>("CanvasLayer/Panel/VBoxContainer/FAQButton");
        FAQButton.Pressed += FAQButton_Pressed;

		var QuitButton = GetNode<TextureButton>("CanvasLayer/Panel/VBoxContainer/QuitButton");
        QuitButton.Pressed += QuitButton_Pressed;
		// teh textures

		// this is such bad code oml im just doing the same thing for everything
		var FAQ_XButton = GetNode<TextureButton>("CanvasLayer/Panel/FAQBG2/GridContainer/XButton");
        FAQ_XButton.Pressed += FAQ_XButton_Pressed;


		// (this was some code that i looked thru to get started idkidkdidkdi) MySingleton.Instance.Experience = 1; // you can't call MySingleton.Experience so you have to go .instance.experience to access it 
	}

    private void FAQ_XButton_Pressed()
    {
		faq_bg.Visible = false;
        
    }

    private void QuitButton_Pressed()
    {
		GetTree().Quit();
    }

    private void FAQButton_Pressed()
    {
		faq_bg.Visible = true; 
    }

    private void OnButtonPressed()
	{
		GD.Print("Start button clicked"); // for error handling and monitoring 
		GetTree().ChangeSceneToFile("res://main.tscn");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
    }

}
