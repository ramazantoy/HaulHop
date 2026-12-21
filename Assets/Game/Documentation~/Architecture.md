# Haul Hop: code architecture

A map of the game's code for someone new to the project. It says where things live and how they connect; the reasons behind
individual choices are in the decision files, and the framework modules have their own documents.

- Game code: `Assets/Game` (assembly `Game`, namespace `HaulHop`, feature namespaces `HaulHop.<Feature>`).
- Framework: `Assets/Framework` (namespace `AF.*`). It never references the game. Per-module docs:
  [`Assets/Framework/Documentation~`](../../Framework/Documentation~/Framework.md).
- Rules the code follows (DI, messages, input modes, pause, async, code style): [`.claude/decisions/Game.Rules.md`](../../../.claude/decisions/Game.Rules.md)
  and the per-topic `Game.<Topic>.md` files next to it. The index is [`Game.md`](../../../.claude/decisions/Game.md).

## Scenes

Scene names live in `Scripts/Scenes.cs` and are the only strings handed to `ISceneLoader`. Scenes are in `Assets/Game/Scenes`.

| Scene | Role |
|---|---|
| `Intro` | Build index 0. Plays the intro video, then loads the menu. Boot Target is Manual: the scene leaves Boot itself. |
| `Menu` | Main menu, settings, credits, friends and lobby panels (UI Toolkit). |
| `Gameplay` | The two-player canyon course (truck crane + buggy), hosted over the network. Uses `CourseCoopScope`. |
| `NetLab` | Small test ground for the network layer; the base of the gameplay scope. Development use. |
| `VehicleLab` | Single-player vehicle tuning ground (`VehicleLabScope`). Development use. |

Any scene can be played directly in the Editor; there is no bootstrap scene. Framework boot steps run on the first scene's scope.

## Game states

States derive from `AF.Core.GameState`. The framework supplies `BootState`, `MenuState` and `PlayingState`; the game adds
`PausedState` (`Scripts/PausedState.cs`). Scene changes go through `ISceneLoader.Load<TState>(scene)` only: `Load<MenuState>(Scenes.Menu)`
from the intro and from `CoopExit`, `Load<PlayingState>(Scenes.Gameplay)` from the lobby panel. A state picks the input mode for its
scene (`InputModes.cs`). Pausing is not a state transition in co-op: `ICoopPause` requests a pause handle for the local player only, so the
partner's clock keeps running. Details: [`Game.Network.md`](../../../.claude/decisions/Game.Network.md).

## Scopes and DI

VContainer is the container; everything is bound and injected through interfaces and constructors.

- `GameRootScope` (`Scripts/GameRootScope.cs`) is the project-wide root. Its prefab is listed in VContainerSettings, so it exists in
  every scene. It registers the loading curtain, the platform backend, player profile, lobby and transport route, `CoopSession`,
  `CoopCampaign`, and calls the framework installers in a fixed order: `UsePlatform`, `UseSave`, `UseInput`, `UseAudio`,
  `UseLocalization`, `UseSettings`. The order matters because later boot steps read what earlier ones loaded.
- One `SceneScope` per scene, registered in `ConfigureScene`: `IntroScope`, `MenuScope`, `NetLabScope` (and its subclass
  `CourseCoopScope`, which overrides `RegisterWorld` to swap in the course, mechanisms, cargo and respawn), `VehicleLabScope`.
- Scene scopes hold references to scene objects as `[SerializeField, Required]` fields and bind them with `RegisterComponent` or
  `RegisterInstance`. Classes with `Tick`/`Start` are `RegisterEntryPoint` so they actually run.
- Shared installers are static helpers, for example `PauseInstaller.Register` (pause, link-lost, finish and partner-left panels) used by the
  co-op scope.
- Messages use MessagePipe. Every message type is declared with `RegisterMessageBroker<T>(options)` by the scope or installer that
  owns it (for example `PlayerProfileChanged` and `LobbyChanged` in the root). Commands and "changed" messages are separate; UI listens only
  to "changed".
- Platform backends: `STORE_STEAM` builds register `SteamPlatform`, `SteamLobby`, `SteamPlayerProfile` and `SteamTransportRoute`; other
  builds register `LocalPlayerProfile`, `LocalLobby` and `NoTransportRoute`. Game code sees only `ILobby`, `IPlayerProfile`, `ITransportRoute`.

## Boot flow: Intro to Menu to Lobby to Gameplay

1. `Intro`: `IntroFlow` (entry point) waits for the framework boot (`IAppBoot`), plays the video, then `Load<MenuState>(Scenes.Menu)`.
2. `Menu`: `MenuPresenter` shows the main menu. `FriendsPanel` and `LobbyPanel` drive `ILobby` (Steam lobby or the local stand-in). Lobby
   state, member list, vehicle picks and rules are in `Scripts/Platform` and `Scripts/Lobby`.
3. Lobby to gameplay: when the host starts, `CoopSession` records what the lobby decided (role, transport) and `LobbyPanel` calls
   `Load<PlayingState>(Scenes.Gameplay)`.
4. `Gameplay`: `NetSession` reads `CoopSession` and starts Mirror as host or client over the route the lobby supplied. `NetLoadingStages`
   keeps the loading curtain up until both sides are ready, then the room phases (`RoomPhase`) run: seating, countdown, run, finish.
5. Back: `CoopExit` is the single way out; it tears the session down and loads the menu. `CoopLeakCheck` in the menu guards against a
   leftover session.

## Assemblies

| Assembly | Folder | Notes |
|---|---|---|
| `Game` | `Scripts` | Almost all game code: course, vehicles, crane, cargo, stations, UI, menu, network rules. |
| `Game.Platform` | `Scripts/Platform` | Store-agnostic contracts (`ILobby`, `IPlayerProfile`, ...). No SDK references. |
| `Game.Steam` | `Scripts/Steam` | Steamworks.NET code; compiles only when the package is present (`GAME_STEAMWORKS`). |
| `Game.Mirror` | `Mirror` | Everything that touches Mirror: net scopes, `NetSession`, vehicle/crane/cargo/station sync, `NetPlayer.prefab`. |
| `Game.Editor` | `Editor` | Course editor tools and validators. Editor only. |
| `Game.Tests` | `Tests` | EditMode tests by feature folder. |
| `Game.Steam.Tests` | `Tests/Steam` | Steam backend tests; defined only with the SDK package. |

Network logic that can be pure (packing, seat rules, pause rules, launch rules) is kept in `Game` as plain classes with tests; Mirror
components stay thin and live in `Game.Mirror`.

## Editor tools, validators and tests

- `Assets/Game/Editor`: `CourseEditorTools` and `CourseRootEditor` (build and inspect the course), `CourseValidator` (course
  layout rules), `HardcodedTextValidator` (UI text must come from Localization). Validators implement the framework's `IValidator` and
  are found automatically.
- Framework validators also check scope registration, missing `[Required]` fields, tween awaiting, scene loading and input-mode use.
- Run everything from the menu `AF > Validate All`, or from the command line with `.claude/scripts/Validate.cs` (`ClaudeValidate.All`).
  `ClaudeValidate.Release` and `ClaudeValidate.Store` run the pre-build checks.
- Tests: Window > General > Test Runner (EditMode), or the Unity CLI `test run`. Filter by assembly (`Game.Tests`).
- Scene and asset setup scripts (`CourseSetup.cs`, `GameplaySceneSetup.cs`, `VehicleArtSetup.cs`, `StationArtSetup.cs`, ...) are in
  `.claude/scripts`; they build or rebuild scene content through editor code rather than by hand.
- Builds go through `AF > Build` only (see [`Build.md`](../../Framework/Documentation~/Build.md)).

## Folder map: `Assets/Game/Scripts`

| Folder | What is in it |
|---|---|
| (root) | `GameRootScope`, `Scenes`, `PausedState`, `InputModes`, `AudioChannels`. |
| `Cargo` | Things the crane carries (planks, crates): body, config, home positions, seat-capture rules. |
| `Course` | Procedural canyon course: layout, road strips, stations, terrain, decor, markers, and `CourseRoot`. |
| `Crane` | Truck crane: rope, magnet pick and drop, limits, input reader, `Feel` (feedback and effects). |
| `Drive` | Checkpoints, progress and respawn tuning for the course. |
| `Fly` | Free camera used to inspect the course. |
| `Fx` | Shared particle helpers. |
| `Intro` | Intro scope, flow and video view. |
| `Loading` | The loading curtain shown during scene changes. |
| `Lobby` | `LocalLobby`, the offline lobby implementation. |
| `Menu` | Main menu, settings, credits, friends and lobby panels, menu audio and music. |
| `Network` | Transport-independent co-op logic: seats, packing, link and ping watch, pause, run clock, campaign, session. |
| `Pause` | Pause, link-lost, finish and partner-left panels and `PauseInstaller`. |
| `Platform` | `Game.Platform` contracts and lobby rules (see Assemblies). |
| `Stations` | Course mechanisms (levers, plates, lifts, seesaws, catapult) and the finish line. |
| `Steam` | `Game.Steam` implementations. |
| `UI` | UI stack, focus rules, control hints and button prompt icons. |
| `VehicleLab` | Single-player test scene scope and HUD. |
| `Vehicles` | Truck and buggy physics: drivetrain, steering, traction, abilities, chase camera, `Feel`. |

Other folders under `Assets/Game` hold assets: `Audio`, `Environment`, `Input`, `Localization`, `Network` (Mirror prefabs and lab
config), `Prefabs`, `Scenes`, `Settings`, `Stations`, `UI` (UXML, USS, fonts), `Vehicles`, `Video`.
