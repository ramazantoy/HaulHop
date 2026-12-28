# Haul Hop

[Türkçe](README.tr.md)

A two-player asymmetric co-op vehicle puzzle game for Windows, built with Unity 6.3 (URP). One player drives a **crane
truck** with a magnet crane; the other drives a nimble **buggy** that can jump and use nitro. Neither can finish the
canyon course alone: the buggy reaches the switches the truck cannot, and the truck lifts, carries and places what the
buggy cannot move.

This is a portfolio project. It is not published on any store. Steam is used only to show the online co-op: lobby,
invite and a Steam relay connection, run with Valve's test app (Spacewar, 480) in a Development build.

![The crane truck lifts the buggy onto a ledge](Media/crane-lift.gif)

## The game

- **Crane truck:** six wheels, a rotating platform, a boom, a rope and a magnet. It lifts the buggy onto ledges and
  carries planks and crates.
- **Buggy:** light and fast, with a jump and a nitro boost.
- **The course:** a horseshoe canyon with five stations: the river gate, the high ledge, the ravine, the seesaw and the
  mine. They use pressure plates, levers, gates, an elevator, carryable planks and a seesaw that launches the buggy.
  Finish with both vehicles on the finish plates; the run is timed.
- **Co-op flow:** Steam lobby, vehicle pick, ready, start together, a loading curtain until both worlds are in, per-player
  pause (the world keeps running), a partner-left dialog, and the host's progress saved per station with Continue in the lobby.
- Keyboard and gamepad menus, hand-drawn menu style, English and Turkish.

| Crate on the seesaw, buggy in the air | Nitro over the gap |
|---|---|
| ![The truck drops a crate on the seesaw and launches the buggy](Media/seesaw.gif) | ![The buggy jumps a gap on the ledge](Media/buggy-jump.gif) |

| The canyon | The main menu |
|---|---|
| ![The canyon course from above](Media/canyon.png) | ![The main menu](Media/menu.png) |

The clips were recorded in the Unity Editor with scripted driving on the game's own physics, not from a co-op session.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Drive | W A S D / arrows | left stick, triggers |
| Handbrake | Left Ctrl | B |
| Buggy jump / nitro | Space / Left Shift | A / X |
| Crane platform / boom | Q E / Z X | D-pad |
| Crane rope out / in | F / R | LB / RB |
| Magnet on / off | Space | A |
| Reset vehicle | Backspace | View |
| Pause | Esc | Menu |

## How it is built

- **Physics:** `WheelCollider` vehicles with traction control and anti-roll, hand-drawn primitive colliders in the
  prefabs, a rope and magnet joint that holds loads level.
- **Networking:** [Mirror](https://github.com/MirrorNetworking/Mirror), server authoritative, over
  [FizzySteamworks](https://github.com/Chykary/FizzySteamworks) with a Steam lobby. Course state (plates, gates,
  elevators, planks, finish) is replicated; the host owns the save.
- **Architecture:** VContainer scopes, MessagePipe messages, UniTask, PrimeTween, versioned JSON saves, input modes,
  pooled audio with moving emitters. Details and the rules the code follows are in the framework documents (see below).
- **Tests and checks:** EditMode tests for the framework and the game rules, and a validator that checks scenes, scope
  registrations and project rules before every build (**AF > Validate All**).

## Running it

1. Install **Unity 6000.3.27f2** (6.3 LTS) with Windows Build Support (IL2CPP).
2. Install [Git LFS](https://git-lfs.com) before cloning: models, textures and audio are stored in it.
3. Open the project. Unity asks about a missing signature for the OpenUPM packages; accept it.
4. Open the `Intro` scene and press Play, or build with **AF > Build > Development**.
5. Co-op needs two instances. For Steam, put `steam_appid.txt` containing `480` next to the exe and have Steam running;
   both players use the Spacewar test app, so you can invite a friend from the in-game lobby. Without Steam the lobby
   falls back to a local host.

Start a Development build with `-nohud` to leave out the debug display, for example when recording.

A Development build carries a local HTTP server from Unity's Pipeline package that runs code sent to it. Do not hand
one out.

## Status

Playable and complete as a showcase. Two players on two machines have finished the whole course over Steam, from the lobby
invite to the finish. Still open: measured client-side latency numbers and a "Reconnect" button for a client that dropped.

## Documentation

Guides to how the game's systems work, in [`Assets/Game/Documentation~/`](Assets/Game/Documentation~/):
[Architecture](Assets/Game/Documentation~/Architecture.md) (start here),
[Vehicles and crane](Assets/Game/Documentation~/Vehicles.md),
[Course and stations](Assets/Game/Documentation~/Course.md),
[Networking](Assets/Game/Documentation~/Networking.md),
[UI and audio](Assets/Game/Documentation~/UIAndAudio.md).

## Repository map

- `Assets/Game/`: the game (`Game` assembly, namespace `HaulHop`).
- `Assets/Framework/`: the reusable framework (`AF.*`), with documents in
  [`Assets/Framework/Documentation~/`](Assets/Framework/Documentation~/). The framework came from a Unity template of
  mine; its own overview is [Framework.md](Assets/Framework/Documentation~/Framework.md).
- `.claude/decisions/`: the decision log, one file per topic, starting from `Game.md`.

## Authorship

Game design, architecture, decisions and review by Ramazan Toy. Much of the code was written with Claude Code under that
direction; those commits carry a Co-Authored-By line. `CLAUDE.md` and `.claude/` hold the rules and the decision log
the work follows.

## License and credits

Source code and the art made for this project (models, sprites, backgrounds, intro video) are MIT ([LICENSE](LICENSE)).
Third-party code, fonts, audio and textures keep their own licenses. Sources and tools, including Meshy for the models, are
listed in [Assets/Game/Credits.txt](Assets/Game/Credits.txt), which is also the game's credits screen.
