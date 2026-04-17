# Football not Soccer

A top-down football game inspired by *Inazuma Eleven* (Nintendo DS). Built in
Godot 4.6 with C#.

## Status

Work in progress. The project is split between a few collaborators:

- **Match (in-game) mechanics** — the on-field gameplay: player control,
  ball handling, passing, AI, etc.
- **Art and design** — character sprites, fields, UI styling.
- **Menus and overworld** — title screen, settings, the Pokémon-style
  exploration scenes, NPCs, dialogue, and the bridge into matches.

The codebase is a placeholder shell — sprites are temporary
[Kenney](https://kenney.nl) assets, dialogue is stubbed text, and the
match flow is being built up incrementally.

## Requirements

- **Godot 4.6 (.NET / C# build)** — the regular Godot binary won't work,
  this project needs the .NET edition.
- **.NET SDK 8.0+** for the C# build (net9.0 on Android targets).
- Windows, macOS, or Linux. The project is configured for the D3D12
  rendering driver on Windows; on macOS or Linux switch the rendering
  device to Vulkan in Project Settings → Rendering.

## Running it

1. Clone the repo.
2. Open Godot (.NET edition) → **Import** → select `project.godot`.
3. Let Godot import assets and the C# build run (first build takes a
   moment as it compiles `Football not Soccer.csproj`).
4. Press **F5** (or the ▶ play button). The main scene is the title menu.

If Godot complains about the C# build, run `dotnet restore && dotnet build`
in the project root and reopen the editor.

## Controls

### Menus

- **↑ / ↓** — move selection
- **Enter / Space** — confirm
- **Esc** — back / cancel

### Overworld

- **WASD** — walk (smooth movement, body rotates to face direction)
- **Space / Enter** — talk to a nearby NPC, advance dialogue
- **Esc** — close dialogue / open the pause menu (Resume / Settings /
  Quit to Main Menu)

### Match (in-game)

- **WASD** — move the controlled player
- **Space** — pass the ball to the most-forward teammate
- **F1** — return to the overworld at the spot where the match was
  triggered (handled by the `BattleReturn` autoload, so it works in
  any scene without the match code knowing about it)

## Game flow

```
Main Menu
   │
   ├── New Game ──► Overworld ◄──┐ (F1 from battle returns here,
   │                    │        │  spawning the player at the saved
   │                    │        │  pre-battle position)
   │                    │        │
   │                    │        └────── Battle (talk to Coach 2x)
   │                    │
   │                    └── Esc ──► Pause Menu
   │                                  ├── Resume
   │                                  ├── Settings
   │                                  └── Quit to Main Menu
   │
   ├── Continue (disabled until save/load is built)
   ├── Settings ──► Settings (placeholder) ──► Back
   └── Quit
```

The Coach NPC in the overworld plays an intro on first talk; on the
second talk he challenges you and the scene transitions into
`battle.tscn`.

## Project layout

```
.
├── project.godot                       # Godot project config
├── Football not Soccer.csproj/.sln     # .NET project files
├── icon.svg                            # window icon
├── addons/
│   └── kenny_spritesheet_importer/     # editor plugin for Kenney sheets
├── assets/
│   ├── sprites/                        # Kenney character + equipment sheets
│   └── tilesheets/                     # field / sport tilesheets
├── scenes/
│   ├── menus/
│   │   ├── main_menu.tscn              # title screen
│   │   └── settings.tscn               # placeholder settings screen
│   ├── maps/
│   │   ├── overworld.tscn              # walkable scene with the Coach NPC
│   │   └── battle.tscn                 # match scene (in-game gameplay)
│   ├── characters/
│   │   ├── player.tscn                 # match player
│   │   ├── overworld_player.tscn       # walkable overworld character
│   │   └── npc.tscn                    # generic NPC instance
│   ├── objects/
│   │   └── ball.tscn                   # match ball
│   └── ui/
│       ├── dialogue_box.tscn           # bottom text box
│       └── pause_menu.tscn             # in-overworld pause overlay
└── scripts/
    ├── GameState.cs                    # autoload singleton (roster, flags, return state)
    ├── BattleReturn.cs                 # autoload — F1 returns from battle to overworld
    ├── MainMenu.cs                     # title screen controller
    ├── SettingsMenu.cs                 # settings stub
    ├── PauseMenu.cs                    # overworld pause overlay controller
    ├── Overworld.cs                    # overworld scene controller (Esc → pause)
    ├── OverworldPlayer.cs              # WASD walking + interact
    ├── DialogueBox.cs                  # text box (lines + Closed signal)
    ├── NPC.cs                          # talkable NPC + challenge → battle
    ├── Player.cs                       # match player
    ├── Ball.cs                         # match ball
    └── TeamManager.cs                  # match team / camera / pass logic
```

## Architecture notes

### `GameState` autoload

`scripts/GameState.cs` is registered as a Godot autoload (see
`project.godot`). It exposes a singleton `GameState.Instance` that
persists across scene changes and holds:

- `TeamRoster` — list of player names (placeholder for real player data).
- `StoryFlags` — string-keyed bool flags for progression.
- `OverworldReturnPosition` — where the overworld should respawn the
  player after a battle. `NPC` writes the player's current position
  here right before swapping in the challenge scene; `Overworld._Ready`
  reads (and clears) it on re-entry.
- `OverworldScenePath` — which overworld scene to come back to. Defaults
  to `res://scenes/maps/overworld.tscn` (also used by **New Game**) and
  is updated by `NPC` to whatever scene the player was in when the
  challenge fired, so multi-map setups will route back correctly.

`HasSave()` is currently a stub that always returns `false`, so the
**Continue** button is disabled. Real save/load slots in here later.

### Menus

All menu scenes are `Control` nodes with a `VBoxContainer` of `Button`s.
Keyboard navigation works out of the box: Godot's default `ui_up` /
`ui_down` / `ui_accept` / `ui_cancel` actions handle selection, and
`GrabFocus()` on `_Ready()` sets the initial focus. Disabled buttons
(like Continue with no save) are skipped automatically by focus
navigation.

Scene transitions go through `GetTree().ChangeSceneToFile(path)` with
constants like `MainMenu.ScenePath`, instead of `PackedScene` exports —
this avoids cyclic scene references between menus.

### Overworld

`OverworldPlayer` is a `CharacterBody2D` with smooth WASD movement. It
rotates the whole body toward its velocity (same pattern as the match
`Player`); the child `Camera2D` has `ignore_rotation = true` so the view
stays upright while the sprite turns. An `InteractArea` child sits at
local `(20, 0)` — because it rotates with the body, the "talk to" check
always points where the player is facing.

NPCs use a separate physics layer so the player's `InteractArea` only
picks up NPCs (not the player's own collider or future walls).

### Dialogue

`DialogueBox` is a `CanvasLayer` UI overlay. It exposes:

- `Show(speaker, lines)` to open it with a list of strings.
- `IsOpen` so the player can suppress movement while a conversation is
  active.
- A `Closed` signal that fires when the box hides (last line dismissed,
  or Esc pressed) — used by NPCs to chain follow-up actions.

### NPCs and battle triggers

`NPC` holds two line sets, `Lines` (intro) and `ChallengeLines`
(rematch / challenge), plus a `ChallengeScenePath`. First talk plays
`Lines`. From the second talk onward — if a challenge is configured —
it plays `ChallengeLines` and subscribes once to `DialogueBox.Closed`;
when the dialogue ends, `GetTree().ChangeSceneToFile(ChallengeScenePath)`
swaps in the battle scene.

The Coach NPC in `overworld.tscn` is set up to bridge into
`scenes/maps/battle.tscn`. Just before the scene swaps, the NPC saves
the player's position (looked up by group, see
`OverworldPlayer.PlayerGroup`) and the current scene's file path into
`GameState`, so the return path knows where to drop the player back.

### Pause menu

`PauseMenu` is a `CanvasLayer` overlay instanced into `overworld.tscn`,
hidden by default. `Overworld._UnhandledInput` toggles it on Esc (when
no dialogue is up). Open: it sets `GetTree().Paused = true`, which
freezes the rest of the world; the menu's own nodes use
`process_mode = WHEN_PAUSED` (`3` in the `.tscn`) so they stay
interactive. Buttons: **Resume** closes and unpauses, **Settings** jumps
to the standalone settings scene (unpausing first, since the overworld
unloads), **Quit to Main Menu** does the same to `MainMenu.ScenePath`.

### Returning from battle

The match scene is intentionally not modified to know about the
overworld. Instead, `BattleReturn` is a tiny autoload registered in
`project.godot` that listens globally for the `return_overworld` input
action (mapped to **F1**). When fired, it checks
`GameState.OverworldReturnPosition` — which is only non-null after an
NPC has armed it for a challenge — and, if the current scene isn't
already the overworld, calls `ChangeSceneToFile` back to
`GameState.OverworldScenePath`. `Overworld._Ready` then teleports the
spawned `OverworldPlayer` (looked up via the `overworld_player` group)
to the saved spot and clears the marker.

### Match (in-game)

The match scene is built around three scripts:

- `Player` (`CharacterBody2D`) — movement, ball detection, shoot/release.
- `Ball` (`RigidBody2D`) — sticks to the holding player at a fixed
  distance from their feet.
- `TeamManager` — owns a list of `Player`s, follows the controlled one
  with the camera, and on `pass` picks the most-forward teammate via dot
  product against the controlled player's `LookDirection`. Whoever
  receives the ball becomes the new controlled player.

## Roadmap

Short-term, in rough order:

- Persist NPC interaction state across overworld re-entries (move
  `_timesTalked` into `GameState.StoryFlags`).
- Save / load slots so **Continue** can light up.
- Real overworld map: tiles, walls, multiple NPCs, scene exits.
- Replace the F1 return key with a proper "match ended" signal once the
  match scene exposes one (the autoload can listen for it instead of
  for input).

Match-side work (handled by collaborators) is tracked separately.

## Collision layers

| Layer | Use                       |
|-------|---------------------------|
| 1     | environment / walls       |
| 2     | match ball                |
| 3     | match players             |
| 5     | overworld NPCs            |

The overworld player sits on layer 1 with mask `1 | 16` so it bumps into
walls and can't walk through NPCs. Its `InteractArea` masks only layer 5
to keep talk-detection clean.

## Credits

- Placeholder sprites by [Kenney](https://kenney.nl) (CC0).
- Godot Engine.
