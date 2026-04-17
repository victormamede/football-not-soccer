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
- **Esc** — close dialogue / return to main menu

### Match (in-game)

- **WASD** — move the controlled player
- **Space** — pass the ball to the most-forward teammate

## Game flow

```
Main Menu
   │
   ├── New Game ──► Overworld ──► (talk to Coach 2x) ──► Battle
   │                    │
   │                    └── Esc ──► Main Menu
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
│       └── dialogue_box.tscn           # bottom text box
└── scripts/
    ├── GameState.cs                    # autoload singleton (roster, flags)
    ├── MainMenu.cs                     # title screen controller
    ├── SettingsMenu.cs                 # settings stub
    ├── Overworld.cs                    # overworld scene controller (Esc → menu)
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
  player after a battle (currently unused — the bridge back from
  `battle.tscn` is not wired up yet).
- `OverworldScenePath` — default scene to load on New Game.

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
`scenes/maps/battle.tscn`.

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

- Return path from `battle.tscn` back to the overworld at the saved
  position (uses `GameState.OverworldReturnPosition`).
- Persist NPC interaction state across overworld re-entries (move
  `_timesTalked` into `GameState.StoryFlags`).
- Save / load slots so **Continue** can light up.
- Real overworld map: tiles, walls, multiple NPCs, scene exits.
- A pause menu in the overworld (replacing "Esc → main menu").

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
