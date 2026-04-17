using Godot;

namespace Scripts;

/// <summary>
/// Smooth-movement walking player for the overworld. Uses the same
/// move_left/right/up/down actions as the match scene but is its own class
/// with no pass/ball logic.
///
/// Rotates the body toward the velocity so the sprite faces where you're
/// walking — the InteractArea child rides along with that rotation, so the
/// "talk to" check always points forward. The Camera2D child has
/// `ignore_rotation = true` so the world doesn't spin.
///
/// Movement is suppressed while a DialogueBox is open so you can't walk
/// away mid-conversation.
/// </summary>
public partial class OverworldPlayer : CharacterBody2D
{
	[Export] private float _speed = 180.0f;
	[Export] private float _acceleration = 20.0f;

	[ExportGroup("References")]
	[Export] private Area2D _interactArea;
	[Export] private DialogueBox _dialogueBox;

	/// <summary>Group name the overworld player joins, so NPCs / autoloads
	/// can find it without holding a direct reference.</summary>
	public const string PlayerGroup = "overworld_player";

	/// <summary>Which way the player is facing, derived from body rotation.</summary>
	public Vector2 FacingDirection => Vector2.Right.Rotated(Rotation);

	public override void _Ready()
	{
		AddToGroup(PlayerGroup);
	}

	public override void _PhysicsProcess(double delta)
	{
		// Freeze movement while dialogue is open.
		bool inputLocked = _dialogueBox != null && _dialogueBox.IsOpen;

		Vector2 moveInput = inputLocked
			? Vector2.Zero
			: Input.GetVector("move_left", "move_right", "move_up", "move_down");

		Velocity = Velocity.MoveToward(
			moveInput * _speed,
			_speed * _acceleration * (float)delta
		);

		// Rotate the whole body to face the movement direction — matches
		// the match-scene Player pattern. The Camera2D is set to ignore
		// this rotation so the view stays upright.
		if (Velocity.LengthSquared() > 0.01f)
			Rotation = Mathf.Atan2(Velocity.Y, Velocity.X);

		MoveAndSlide();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_accept")) return;
		if (_dialogueBox != null && _dialogueBox.IsOpen) return;
		if (_interactArea == null) return;

		// Find the nearest NPC inside our interact area and talk to it.
		foreach (Node2D body in _interactArea.GetOverlappingBodies())
		{
			if (body is NPC npc)
			{
				npc.Interact(_dialogueBox);
				GetViewport().SetInputAsHandled();
				return;
			}
		}
	}
}
