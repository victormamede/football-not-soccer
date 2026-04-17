using Godot;

namespace Scripts;

/// <summary>
/// Autoload that lets the player leave the match scene and return to the
/// overworld without the match scene needing to know anything about
/// overworld navigation. Listens globally for the
/// <c>return_overworld</c> input action; if it fires while we have a
/// saved overworld return position (set by <see cref="NPC"/> right before
/// entering a challenge), we change scenes back to
/// <see cref="GameState.OverworldScenePath"/>.
///
/// The "do we have a return position?" check is what keeps this hotkey
/// from doing anything in the main menu, in the overworld itself, or on
/// fresh launches — only a battle entered from the overworld arms it.
/// </summary>
public partial class BattleReturn : Node
{
	public override void _UnhandledInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("return_overworld")) return;

		var state = GameState.Instance;
		if (state == null) return;
		if (state.OverworldReturnPosition is null) return;
		if (string.IsNullOrEmpty(state.OverworldScenePath)) return;

		// Don't bounce out of the overworld with the same key.
		var current = GetTree().CurrentScene;
		if (current != null && current.SceneFilePath == state.OverworldScenePath) return;

		GetViewport().SetInputAsHandled();
		GetTree().ChangeSceneToFile(state.OverworldScenePath);
	}
}
