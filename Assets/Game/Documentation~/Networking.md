# Co-op networking

Haul Hop is a two-player game: one player drives the crane truck, the other the buggy. This guide describes how the two
machines are connected, who owns what, and where each rule lives. Paths are relative to `Assets/Game/`.

## Overview

The game is **host-authoritative**. One machine (the host) runs the whole simulation: both vehicles, the crane, the magnet,
the cargo and the course mechanisms. The other machine (the client) simulates nothing. It sends its input and draws what the
host replicates.

```
        HOST (server + local player)                    CLIENT
 ┌────────────────────────────────────────┐      ┌─────────────────────────────┐
 │ Physics: truck, buggy, crane, magnet,  │      │ Proxies only: kinematic     │
 │ cargo, lifts, seesaws, gates           │      │ bodies, no WheelColliders,  │
 │                                        │      │ no joints                   │
 │ NetHostDrive  (reads both seats)       │      │ NetClientDrive (reads input)│
 │ CommandInbox  (client commands)  <────────────  SeatCommand (unreliable)    │
 │ CoopCampaign  (saved progress)         │      │                             │
 │                                        │      │                             │
 │ NetRoom / NetCrane / NetCargo /        │ ───> │ same objects, read-only     │
 │ NetStations / NetworkTransform*        │ SyncVar / transform snapshots      │
 └────────────────────────────────────────┘      └─────────────────────────────┘
        Transport: Steam (Fizzy) or KCP (local / editor)
        Lobby: Steam lobby (or LocalLobby), independent of the game session
```

| Concern | Owner | Main classes |
|---|---|---|
| Physics, seat rules, run clock, finish | Host | `Mirror/NetHostDrive.cs` |
| Client input | Client, sent to host | `Mirror/NetClientDrive.cs`, `Scripts/Network/ControlPacking.cs` |
| Shared state (seats, phase, pause, time) | Host writes, both read | `Mirror/NetRoom.cs` |
| Saved progress | Host machine only | `Scripts/Network/CoopCampaign.cs` |
| Session role, transport, address | Each machine, locally | `Scripts/Network/CoopSession.cs` |
| Pause | Each player, locally | `Scripts/Network/CoopPause.cs` |

Code is split in two assemblies. `Game` (`Scripts/Network/`, `Scripts/Platform/`) holds engine-light, testable rules and does
not know Mirror. `Game.Mirror` (`Mirror/`) holds everything that touches Mirror. `Game.Steam` (`Scripts/Steam/`) holds
everything that touches the Steamworks SDK. Steam types never reach `Game` or `Game.Mirror`; they are reached through small
interfaces in `Scripts/Platform/` (`ILobby`, `ITransportRoute`, `IGameInProgress`).

## Packages and transports

- **Mirror 96.11.6** is embedded in `Packages/com.mirror-networking.mirror/` (not under `Assets/`, so the project's code
  scans do not flag Mirror's own `Instantiate`/`LoadScene` calls). Examples, hosting helpers, authenticators and unused
  transports are removed. When updating, apply the same removals.
- **FizzySteamworks 6.0.1** (MIT) is embedded in `Packages/com.mirror.steamworks.net/`. Its asmdef carries the same define
  constraint as the other Steam assemblies, so builds without Steam do not compile it.
- **KCP** is the fallback transport for the Editor, two-window testing and builds without Steam. The scene is always built
  with KCP; `NetSession.UseTransport` adds `FizzySteamworks` at runtime (`#if STORE_STEAM`) and makes it the wrapped transport
  of `LatencySimulation`, so the simulated latency works on both.
- Nothing is spawned from prefabs except one empty player object (`Mirror/NetPlayer.prefab`) per connection. Everything else
  is a scene object. Mirror only sends scene objects to a ready client that has a player object, so
  `NetLabNetworkManager.autoCreatePlayer` must stay on (`NetSession.Start` logs an error otherwise).
- Mirror activates scene objects from code. A Rigidbody that detaches itself from its hierarchy in `Awake` during that
  activation never enters the physics simulation, which is why `TruckCrane.Start` toggles the magnet off and on.

## Session model

`Scripts/Network/CoopSession.cs` (root-scope singleton) is the single answer to "is there a co-op session, and in which role":

- `Role` (`None` / `Host` / `Client`), `Transport` (`Kcp` / `Steam`), `Address`, `HostSeat`.
- The menu calls `Host(...)` or `Join(...)`. The network scene takes the request exactly once with `TakeRequest()`.
- `End()` clears everything. `Interrupt()` keeps role and address but drops the pending request; nothing calls it yet
  (see Known limits).
- It implements `IGameInProgress`, so the Steam lobby ignores invitations while a game is running.

`Mirror/NetSession.cs` starts and stops Mirror for the scene. Without a lobby request (scene opened directly in the Editor,
a Multiplayer Play Mode player, or `-netjoin` on the command line) it creates its own request: the main Editor hosts, the
other joins over KCP. It turns on Run In Background for the session (an unfocused window would otherwise freeze and drop the
connection) and restores the old value in `Stop()`.

`Scripts/Network/CoopExit.cs` is the **only** way back to the menu. The order is fixed: stop the network, leave the lobby,
`CoopSession.End()`, load the menu. The network must stop before the scene is replaced because Mirror does not stop itself
when its objects are destroyed. `CoopLeakCheck` (`Scripts/Menu/`) logs an error and ends the session if the menu opens while a
session is still active.

## Lobby

The lobby is separate from the game session. Contract: `Scripts/Platform/ILobby.cs` and `LobbyChanged`. Implementations:

- `Scripts/Steam/SteamLobby.cs`: friends-only, two members. Lobby data `game=haulhop` (a lobby of another game is left
  immediately, since the shared test app id is used by many games) and `server` (host's Steam id, published once the host
  is listening). Member data `ready` and `vehicle`. Rich presence `connect` lets a friend join from the friends list.
  Invitations work through `InviteUserToLobby` (an in-game friend list, no overlay needed) and the `+connect_lobby` launch
  argument.
- `Scripts/Lobby/LocalLobby.cs`: single-player stand-in for the Editor and non-Steam builds. Start hosts over KCP.

If the lobby owner leaves, `SteamLobby` closes the lobby, so the game ends with the host.

**Vehicle picks** (`Scripts/Platform/VehiclePickRules.cs`, `LobbyRules.cs`). `LobbyVehicle` is `None`, `Truck` or `Buggy`.
Nobody can pick the vehicle the other player holds. If both end up with the same one, the owner wins and the guest must
yield (`GuestMustYield`) and loses their ready flag. Both sides read the same lobby data and reach the same answer without
a message. `LobbyRules.CanStart`: only the owner can start; the owner must hold a vehicle; every other member must be ready;
with two members both vehicles must be chosen and different. A lobby of one can start: the friend then joins the running game
through the published server address and takes the other vehicle.

**Start.** `Scripts/Menu/LobbyPanel.cs` calls `CoopSession.Host(transport, SeatRules.Of(vehicle))`. The guest sees the
`server` value and calls `CoopSession.Join`. The host's vehicle is fixed for the game.

## Server-authoritative driving

Seats (`Scripts/Network/SeatRules.cs`, `Seating.cs`): the host holds the seat chosen in the lobby; the client takes the
other. `Join` and `Leave` only change the client's seat. With no client the other vehicle stays parked.

Input flow, client to host:

1. `NetClientDrive.Tick` (each frame) reads vehicle and crane input and packs it with `ControlPacking.Pack` into a
   `SeatCommand`: sequence number, axes as signed bytes, held flags (handbrake, nitro, paused), and press counters for jump
   and magnet toggle.
2. `NetRoom.Send` is an unreliable `[Command(requiresAuthority = false)]` on the single shared `NetRoom`. The host ignores
   commands from its own local connection.
3. `NetHostDrive.OnCommand` passes it to `CommandInbox` (`Scripts/Network/CommandInbox.cs`). The inbox drops commands that are
   not newer (wrap-aware sequence compare). Presses use counters, so a lost packet never loses a press and a repeated one
   never double-fires. After `CommandTimeout` seconds of silence the seat is parked.
4. `NetHostDrive.Tick` applies controls to each vehicle (`Drive`) and the crane, through `SeatControlRule`, then calls
   `NetRoom.Publish`.

`SeatControlRule`: input passes only while the room is `Running` and that seat's player is not paused; otherwise the vehicle
is `Parked` (handbrake on) and the crane `Idle`. A magnet that holds cargo keeps holding it.

The client's own engine sound responds to its throttle immediately (`ShowLocalThrottle`); everything else waits for the host.
A client can ask for its vehicle to be put back (`CmdReset`). The host also puts a vehicle back when it falls out of the world
(`IRespawn.Fallen`).

## Replicated state

| Object | What it carries | Notes |
|---|---|---|
| `NetRoom` (`Mirror/NetRoom.cs`) | `_hostSeat`, `_clientSeat`, `_phase`, `_hostPaused`, `_clientPaused`, `_appliedSequence`, `_latency`, `_elapsed`, `_finishPlates` (SyncVars) | One object; host writes via `Publish` each tick. Also the carrier of the three commands: `CmdSend`, `CmdReady`, `CmdReset`. |
| `NetCrane` (`Mirror/NetCrane.cs`) | yaw, pitch, cable length, magnet on, load (`NetworkIdentity`) | Turret, boom and magnet transforms travel as `NetworkTransformUnreliable` beside the vehicles so all are drawn from the same moment. `TruckCrane.BecomeProxy` on the client. |
| `NetCargo` (`Mirror/NetCargo.cs`) | transform only | Host simulates; client copy is a proxy (`CargoBody.BecomeProxy`). `PutAt` teleports on both sides. |
| `NetStations` (`Mirror/NetStations.cs`) | one short `byte[]` for all mechanisms (gates, switches), lifts and seesaw boards as transforms | Course objects are rebuilt from config, so they have no network identity of their own; `Bind` points the transform syncs at the rebuilt platforms. Host publishes only when the array changes (`NetStationsDrive`, `StationsPacking`). |
| Vehicles | `NetVehicle`, `NetRig`, transform sync | Client bodies are kinematic proxies (`VehicleBody.BecomeProxy`); wheel contact, steering and similar travel as SyncVars. |

Transforms for trucks, buggy, magnet, cargo and platforms use `NetworkTransformUnreliable` with sync on every interval
(`onlySyncOnChange` off) and rotation compression off; otherwise a hanging load jitters when its parts are not drawn from the
same snapshot. Components added with `AddComponent` default to client authority and a 50 ms interval, so the editor setup
script overrides both.

**RoomPhase** (`Scripts/Network/RoomPhase.cs`): `Waiting`, `Running`, `Finished`. `RoomPhaseRule.Of` returns `Running` only
when the client is seated **and** has reported that its world arrived (`CmdReady`, sent once per connection by
`NetClientDrive`). While `Waiting`, both vehicles and the crane are parked, including the host's; the camera stays free.
`Finished` is set by the host when both vehicles reach the finish line (`IFinishLine`) and stays final even if the partner
leaves. A client leaving clears its ready flag, which returns the room to `Waiting`.

## Client loading stages

`Mirror/NetLoadingStages.cs` keeps the loading curtain (`ILoadingCurtain.Hold()`, implemented by the loading screen) up on
the client until the game runs, so an empty scene is never visible. It takes the hold in its constructor, before the scene
loader uncovers the new scene. `ClientStageRule` (`Scripts/Network/ClientStage.cs`) maps state to a stage and a line on the
loading screen:

`Connecting` -> `FindingRoute` (Steam only, from `ITransportRoute.FindingRoute`) -> `World` (connected, scene objects not
here yet) -> `Starting` (world here, phase still `Waiting`) -> `Done` (curtain released).

`ClientStageWatch` sums time spent in `World` + `Starting`; past `NetLabConfig.WorldTimeout` the session gives up
(`NetLabDrive.GiveUp`), which ends in the "could not connect" dialog. Connecting stages are covered by the transport's own
timeouts. The host never waits behind the curtain.

## Pause

There is no global pause. `Time.timeScale` stays at 1 in co-op, because stopping physics on the host would freeze the other
player. Each player has their own pause: `CoopPause` (`Scripts/Network/CoopPause.cs`) switches the game state between
`PlayingState` and `PausedState`; it never touches the clock. A paused player's seat is parked by `SeatControlRule` while the
other player's world keeps running. The parked vehicle is not protected and can be pushed.

The paused flag reaches the other side as a state, not an event: the client sets `PausedFlag` in every `SeatCommand`, and the
host publishes `_hostPaused` / `_clientPaused` in `NetRoom`. Silence is **not** treated as pause; it is a link problem. The
partner sees a notice (`UI/Hints/PartnerPausedNotice.cs`). The pause menu has its own document and UI stack
(`Scripts/Pause/PausePresenter.cs`, `PausePanel.cs`, `PauseInstaller.cs`). The Steam overlay opening pauses only the local
player (`OverlayPauseRoute`). Esc behind the loading curtain leaves to the menu instead of opening a menu nobody can see.

## Link lost and partner left

**Link lost (client)**: `LinkWatch` (`Scripts/Network/LinkWatch.cs`) is a pure state machine: `Ok`, `Stalled`, `Lost`,
`Failed`. Silence longer than `StallSeconds` only raises `Stalled` (it can recover). `Lost` (was connected) and `Failed`
(never connected) come from the transport giving up and are final, so the dialog does not flicker. Silence is measured with
Mirror's `NetworkConnection.lastMessageTime`, sampled in `NetLabDrive.WatchLink`. Timeouts (`Scripts/Network/NetLabConfig.cs`):
stall 1 s, KCP connection timeout 20 s, Steam connect timeout 25 s. On Steam the connected-drop timeout is set through
`ITransportRoute.SetDropTimeout` (`Scripts/Steam/SteamTransportRoute.cs`). `LinkLostPresenter` / `LinkLostPanel`
(`Scripts/Pause/`) show a modal whose way out is the main menu through `CoopExit.ToMenu`.

**Partner left (host)**: the host's link is never "lost"; no client is the waiting room. `PartnerWatch` reports `Gone` once a
partner has connected and then disconnected, unless the course is finished. `PartnerLeftPresenter` / `PartnerLeftPanel` show a
modal with "invite again" (`ILobby.Invite`; the partner is remembered while still in the lobby) and "main menu". It closes
by itself when the partner returns. There is no timeout: the host waits as long as they like.

`NetLabNetworkManager.OnServerDisconnect` ignores a late disconnect of a stale connection, so it cannot clear the seat of
a player who has joined since.

## Ping display

`IPingSource` is implemented by `NetLabDrive`. The value is Mirror's own RTT (`NetworkTime.rtt` on the client,
`RemoteConnection.rtt` on the host), which is transport independent and includes the simulated latency. `PingDisplay.Of`
(`Scripts/Network/PingDisplay.cs`) turns it into whole milliseconds and a band (good below 80 ms, fair below 150 ms, poor
above); thresholds and refresh interval are in `NetLabConfig`. The HUD (`UI/Hints/PingNotice.cs`) is for everyone. The text
debug HUD (`Mirror/NetLabHud.cs`, `DebugDisplay.Enabled`) exists only in the Editor and Development builds.

## Host save and resume

`CoopCampaign` (`Scripts/Network/CoopCampaign.cs`) is a `Savable<CoopCampaignData>` in the Global save document, key
`coop.campaign`, with two fields: `station` (furthest station both vehicles have entered; 0 is the start) and `elapsed`
(run time at that moment). Only the host machine reads or writes it; a client's file is never used. `NetHostDrive` sees it
through `ICoopCampaign`.

- **Write**: when `IRespawn.StationsCleared` exceeds the saved station, `Advance` then `Save`. `Advance` only moves forward.
  When the course finishes, the progress is reset and saved once. Quitting does not write separately; the save service
  writes changed globals on suspend and quit.
- **Resume**: on the first host tick with saved progress, `IRespawn.Resume(station)` makes that station's entry the
  checkpoint, `RunClock.Resume(elapsed)` restores the time, and both vehicles are put at the entry. They wait there in
  `Waiting` until both players are in. The client receives no extra message; position and time arrive through `NetRoom`.
- **Lobby**: the owner sees "Saved progress: station N" and a "Start over" button while progress exists
  (`Scripts/Menu/CampaignChoice.cs`, `LobbyPanel.cs`). Start continues the saved run; Start over resets and saves first.
  A client only joins whatever the host loaded.

Physics state is deliberately not saved (vehicle poses, cargo, mechanisms, the crane, a load on the magnet). A joint-driven
hanging load cannot be restored exactly, so a resume restarts the station from its entry.

## Known limits

- **No reconnect.** A dropped client cannot rejoin the same seat and run. After a drop the host can invite the partner
  again from the partner-left dialog, but the client has to enter through the lobby again. `CoopSession.Interrupt()` and a
  `Partner` concept are reserved for this and unused.
- **Progress is per station**, not per position. Mid-station progress is lost on resume.
- **Not measured**: client-side numbers (round trip, input-to-screen delay, hanging-load jitter). The targets were a
  per-frame load step under 1 cm and playable control at about 120 ms round trip; they have not been verified on real
  connections. The host-only measurement of the hanging load's frame step was 0.2 mm.
- **Host disconnect is not announced.** When the host quits deliberately the client sees the generic link-lost dialog; there
  is no separate message, since Mirror may not flush messages while shutting down.
- **Steam specifics** are only partly exercised: a full run between two machines covered the invitation, the route-finding
  state, the connection, the finish and a clean exit. The connected-drop timeout has only been checked in code and unit
  tests. The shared test app id is used, so lobbies of other games can appear and are filtered by the `game` lobby data.
- **Gamepad**: the pause menu is opened with Esc; there is no gamepad Start binding.
- **Two players only.** `NetLabNetworkManager` tracks a single `RemoteConnection`; the lobby is capped at two members.
- **Prediction** is not used. Client input reaches the world only after a full round trip. If the buggy proves too laggy on
  real connections, client authority for the buggy while it carries nothing is the first option to evaluate.
