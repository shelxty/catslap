using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{
	private Control Menu;
	private Control FAQPanel; 

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Visible = true; 
		Menu = GetNode<Control>("Control");
		FAQPanel = GetNode<Panel>("Control/Panel");
		
		Menu.Visible = false;
		FAQPanel.Visible = false;

		var ContinueButton = GetNode<TextureButton>("Control/Menu/ContinueButton"); // im just brute forcing it atp 
		ContinueButton.Pressed += ContinueButtonPressed; // like every single button has its own separae method this kinda sucks ngl

		var FAQButton = GetNode<TextureButton>("Control/Menu/FAQButton");
		FAQButton.Pressed += FAQButtonPressed;
		var FAQXButton = GetNode<TextureButton>("Control/Panel/FAQBG/GridContainer/XButton");
		FAQXButton.Pressed += FAQXButtonPressed;

		var RestartButton = GetNode<TextureButton>("Control/Menu/RestartButton");
		RestartButton.Pressed += RestartButtonPressed;

		var QuitButton = GetNode<TextureButton>("Control/Menu/QuitButton");
		QuitButton.Pressed += QuitButtonPressed;

	}

	private void ContinueButtonPressed()
	{
		Menu.Visible = false;
		GetTree().Paused = false;
		FAQPanel.Visible = false; 
	}

	private void FAQButtonPressed()
	{
		FAQPanel.Visible = true; 
	}
	private void FAQXButtonPressed()
	{
		FAQPanel.Visible = false; 
	}

	private void RestartButtonPressed()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://titlescreen.tscn");
		FAQPanel.Visible = false; 
	}

	private void QuitButtonPressed()
	{
		GetTree().Quit(); 
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel"))
		{
			Menu.Visible = true;
			GetTree().Paused = true; // pause everything while the menu's visible 
		}
    }


}
