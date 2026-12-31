using Godot;
using System;

public partial class ResultsScreen : CanvasLayer
{
	// Called when the node enters the scene tree for the first time.

	private RichTextLabel overviewText;
	private string NextLevelPath = "";
	private Button NextLevelButton; 

	public override void _Ready()
	{
		Visible = false; // hide the results screen until it's needed

		NextLevelButton = GetNode<Button>("NextLevelButton");
		NextLevelButton.Pressed += () => GetTree().ChangeSceneToFile(NextLevelPath); // woah cool notation makes it easier ngl
		// learning what += () => means!!

		var RestartLevelButton = GetNode<Button>("RestartLevelButton");
		RestartLevelButton.Pressed += () => GetTree().ReloadCurrentScene();

		var QuitButton = GetNode<Button>("QuitButton");
		QuitButton.Pressed += () => GetTree().Quit();

		overviewText = GetNode<RichTextLabel>("OverviewText");
	}

	public void ShowResults(string LevelName, bool passed, int percent, string NextPath)
	{
		Visible = true;
		
		// okay this is a bit confusing but 
		NextLevelPath = NextPath; // basically the DEFINED VARIABLE nextlevelpath is equal to the PARAMETER nextpath
		
		if (!passed || NextPath == "")
		{
			NextLevelButton.Disabled = true; // if there is no next scene or the person didn't pass, disable the next level button
		}

		string result; 
		if (passed)
		{
			result = "PASS";
		}
		else
		{
			result = "FAIL";
		}

		overviewText.Text = $"You completed level {LevelName}! Congratulations!\n\nRESULT: {result}\n\nAccuracy: {percent}%\nMax Combos: TBD";

	}

	
}
