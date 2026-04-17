using Godot;

namespace Scripts;

/// <summary>
/// In-overworld pause overlay. Sits on a CanvasLayer above the world and is
/// hidden by default; <see cref="Open"/> shows it and pauses the SceneTree,
/// <see cref="Close"/> hides it and unpauses.
///
/// The menu itself runs with <c>ProcessMode.WhenPaused</c> so its input and
/// button handlers keep working while the rest of the tree is frozen.
///
/// Emits <see cref="Closed"/> when it is dismissed via Resume / ESC, so the
/// owning scene can know the player is back in control.
/// </summary>
public partial class PauseMenu : CanvasLayer
{
	[Signal] public delegate void ClosedEventHandler();

	[ExportGroup("References")]
	[Export] private Control _root;
	[Export] private Button _resumeButton;
	[Export] private Button _settingsButton;
	[Export] private Button _quitButton;

	public bool IsOpen => _root != null && _root.Visible;

	public override void _Ready()
	{
		// Start hidden; the overworld opens us on demand.
		if (_root != null) _root.Visible = false;

		_resumeButton.Pressed += OnResumePressed;
		_settingsButton.Pressed += OnSettingsPressed;
		_quitButton.Pressed += OnQuitPressed;
	}

	public void Open()
	{
		if (IsOpen) return;
		if (_root != null) _root.Visible = true;
		GetTree().Paused = true;
		_resumeButton?.GrabFocus();
	}

	public void Close()
	{
		if (!IsOpen) return;
		if (_root != null) _root.Visible = false;
		GetTree().Paused = false;
		EmitSignal(SignalName.Closed);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!IsOpen) return;

		// ESC also dismisses the pause menu.
		if (@event.IsActionPressed("ui_cancel"))
		{
			Close();
			GetViewport().SetInputAsHandled();
		}
	}

	// --- Buttons ---------------------------------------------------------

	private void OnResumePressed() => Close();

	private void OnSettingsPressed()
	{
		// TODO: in-place settings overlay. For now, jump to the standalone
		// settings scene — leaving pause means the overworld unloads, which
		// matches the existing main-menu Settings flow.
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://scenes/menus/settings.tscn");
	}

	private void OnQuitPressed()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile(MainMenu.ScenePath);
	}
}
