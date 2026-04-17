using Godot;

namespace Scripts;

/// <summary>
/// Placeholder overworld scene controller. A real walking player, NPCs,
/// and battle triggers get built on top of this later — for now it just
/// shows "you are in the overworld" and lets ESC return to the main menu
/// so the scene-flow is testable.
/// </summary>
public partial class Overworld : Node2D
{
	public override void _UnhandledInput(InputEvent @event)
	{
		// Temporary: ESC returns to main menu while we're still scaffolding.
		// Once there's a real pause menu, this hook moves there instead.
		if (@event.IsActionPressed("ui_cancel"))
			GetTree().ChangeSceneToFile(MainMenu.ScenePath);
	}
}
