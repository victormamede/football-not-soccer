using Godot;

namespace Scripts;

/// <summary>
/// Title-screen controller. Keyboard-first: the first button grabs focus on
/// _Ready, and Godot's built-in ui_up / ui_down / ui_accept actions handle
/// the rest.
/// </summary>
public partial class MainMenu : Control
{
	public const string ScenePath = "res://scenes/menus/main_menu.tscn";
	private const string SettingsScenePath = "res://scenes/menus/settings.tscn";

	[ExportGroup("Buttons")]
	[Export] private Button _newGameButton;
	[Export] private Button _continueButton;
	[Export] private Button _settingsButton;
	[Export] private Button _quitButton;

	public override void _Ready()
	{
		_newGameButton.Pressed += OnNewGamePressed;
		_continueButton.Pressed += OnContinuePressed;
		_settingsButton.Pressed += OnSettingsPressed;
		_quitButton.Pressed += OnQuitPressed;

		// Continue is only enabled when a save exists. Disabled buttons are
		// automatically skipped by Godot's focus navigation.
		_continueButton.Disabled = !GameState.Instance.HasSave();

		_newGameButton.GrabFocus();
	}

	private void OnNewGamePressed()
	{
		GameState.Instance.NewGame();
		GetTree().ChangeSceneToFile(GameState.Instance.OverworldScenePath);
	}

	private void OnContinuePressed()
	{
		// TODO: wire up save loading.
		GD.Print("Continue pressed — save/load not implemented yet.");
	}

	private void OnSettingsPressed()
	{
		GetTree().ChangeSceneToFile(SettingsScenePath);
	}

	private void OnQuitPressed()
	{
		GetTree().Quit();
	}
}
