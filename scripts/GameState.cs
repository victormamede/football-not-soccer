using Godot;
using System.Collections.Generic;

namespace Scripts;

/// <summary>
/// Autoload singleton that persists across scenes. Holds the team roster,
/// story flags, and the overworld return position so state survives the
/// overworld <-> battle transitions.
/// </summary>
public partial class GameState : Node
{
	public static GameState Instance { get; private set; }

	// --- Persistent state ---

	/// <summary>Names (or ids) of the players on the user's team.</summary>
	public List<string> TeamRoster { get; private set; } = new();

	/// <summary>Story / progression flags, keyed by string id.</summary>
	public Dictionary<string, bool> StoryFlags { get; private set; } = new();

	/// <summary>
	/// Where the overworld should spawn the player when it is re-entered
	/// (e.g. after returning from a battle). Null = use the default spawn.
	/// </summary>
	public Vector2? OverworldReturnPosition { get; set; } = null;

	/// <summary>Default overworld scene to load on New Game.</summary>
	public string OverworldScenePath { get; set; } = "res://scenes/maps/overworld.tscn";

	// --- Lifecycle ---

	public override void _Ready()
	{
		Instance = this;
	}

	/// <summary>Resets state for a new playthrough.</summary>
	public void NewGame()
	{
		TeamRoster.Clear();
		StoryFlags.Clear();
		OverworldReturnPosition = null;

		// Seed a placeholder roster — your friend working on match mechanics
		// can replace this with real player data later.
		TeamRoster.Add("Player 1");
		TeamRoster.Add("Player 2");
		TeamRoster.Add("Player 3");
	}

	// --- Save / load stubs ---

	/// <summary>True when a save file exists and Continue should be enabled.</summary>
	public bool HasSave()
	{
		// TODO: implement real save detection once save/load is designed.
		return false;
	}

	// --- Flag helpers ---

	public bool GetFlag(string name)
		=> StoryFlags.TryGetValue(name, out bool value) && value;

	public void SetFlag(string name, bool value)
		=> StoryFlags[name] = value;
}
