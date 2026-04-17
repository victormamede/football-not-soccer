using Godot;

namespace Scripts;

/// <summary>
/// Overworld scene controller. Owns the pause menu and handles the
/// post-battle return: when <see cref="GameState.OverworldReturnPosition"/>
/// is set on enter, the spawned player is moved there.
///
/// ESC opens the pause menu. While dialogue is open the dialogue box
/// already consumes ESC (to close itself), so the pause menu won't fire.
/// </summary>
public partial class Overworld : Node2D
{
	[ExportGroup("References")]
	[Export] private OverworldPlayer _player;
	[Export] private DialogueBox _dialogueBox;
	[Export] private PauseMenu _pauseMenu;

	public override void _Ready()
	{
		// If we just came back from a battle (or any other scene) with a
		// saved position, drop the player there instead of the scene's
		// default spawn. Then clear the marker so future fresh entries
		// (e.g. from "New Game") use the default.
		if (_player != null && GameState.Instance.OverworldReturnPosition is Vector2 spawn)
		{
			_player.GlobalPosition = spawn;
			GameState.Instance.OverworldReturnPosition = null;
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_cancel")) return;

		// Don't open the pause menu mid-conversation — the dialogue box
		// handles ESC itself in that case, but if events ever slip past
		// it we still want to be defensive here.
		if (_dialogueBox != null && _dialogueBox.IsOpen) return;

		if (_pauseMenu == null) return;

		if (_pauseMenu.IsOpen) _pauseMenu.Close();
		else _pauseMenu.Open();

		GetViewport().SetInputAsHandled();
	}
}
