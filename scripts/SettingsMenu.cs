using Godot;

namespace Scripts;

/// <summary>
/// Placeholder settings screen. Real controls (volume, video, key bindings)
/// get added later — for now it has just a Back button so the navigation
/// flow is testable end-to-end.
/// </summary>
public partial class SettingsMenu : Control
{
	[Export] private Button _backButton;

	public override void _Ready()
	{
		_backButton.Pressed += OnBackPressed;
		_backButton.GrabFocus();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		// ESC (or whatever is bound to ui_cancel) also goes back.
		if (@event.IsActionPressed("ui_cancel"))
			OnBackPressed();
	}

	private void OnBackPressed()
	{
		GetTree().ChangeSceneToFile(MainMenu.ScenePath);
	}
}
