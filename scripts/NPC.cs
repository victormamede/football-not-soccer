using Godot;

namespace Scripts;

/// <summary>
/// A non-player character that can be talked to. On the first interaction
/// the normal <see cref="Lines"/> play; after that, if
/// <see cref="ChallengeLines"/> and <see cref="ChallengeScenePath"/> are
/// set, the NPC plays the challenge dialogue and transitions to the given
/// scene once the text box closes (e.g. into a match).
///
/// Leaving ChallengeScenePath empty means the NPC is a pure "flavor" NPC
/// and will just re-play its lines on every talk.
/// </summary>
public partial class NPC : StaticBody2D
{
	[Export] public string SpeakerName { get; set; } = "NPC";

	/// <summary>Lines shown on the first talk (and repeats, if no challenge).</summary>
	[Export] public string[] Lines { get; set; } = new[]
	{
		"Hello, world!",
		"This is a placeholder NPC."
	};

	/// <summary>Lines shown on the second (and later) talk.</summary>
	[Export] public string[] ChallengeLines { get; set; } = System.Array.Empty<string>();

	/// <summary>
	/// When non-empty and ChallengeLines are set, the NPC transitions to
	/// this scene once the challenge dialogue closes. Typically a battle
	/// scene like res://scenes/maps/battle.tscn.
	/// </summary>
	[Export(PropertyHint.File, "*.tscn")] public string ChallengeScenePath { get; set; } = "";

	private int _timesTalked = 0;
	private bool _battlePending = false;

	public void Interact(DialogueBox dialogueBox)
	{
		if (dialogueBox == null) return;
		if (dialogueBox.IsOpen) return;

		bool hasChallenge =
			ChallengeLines != null && ChallengeLines.Length > 0 &&
			!string.IsNullOrEmpty(ChallengeScenePath);

		bool runChallengeNow = hasChallenge && _timesTalked >= 1;

		string[] linesToShow = runChallengeNow ? ChallengeLines : Lines;
		if (linesToShow == null || linesToShow.Length == 0) return;

		_timesTalked++;
		dialogueBox.Show(SpeakerName, linesToShow);

		if (runChallengeNow && !_battlePending)
		{
			_battlePending = true;
			// One-shot subscribe: when the dialogue closes we change scenes.
			dialogueBox.Closed += OnChallengeDialogueClosed;
		}
	}

	private void OnChallengeDialogueClosed()
	{
		// The NPC is about to be freed by the scene change, so we don't
		// need to unsubscribe — but clearing the flag keeps things tidy
		// if anything re-enters before the change completes.
		_battlePending = false;

		// Remember where to drop the player when they come back from the
		// challenge scene (handled by Overworld._Ready / BattleReturn
		// autoload). Find the player via group so we don't need a hard
		// reference here.
		var player = GetTree().GetFirstNodeInGroup(OverworldPlayer.PlayerGroup) as Node2D;
		if (player != null)
			GameState.Instance.OverworldReturnPosition = player.GlobalPosition;

		var currentScene = GetTree().CurrentScene;
		if (currentScene != null && !string.IsNullOrEmpty(currentScene.SceneFilePath))
			GameState.Instance.OverworldScenePath = currentScene.SceneFilePath;

		GetTree().ChangeSceneToFile(ChallengeScenePath);
	}
}
