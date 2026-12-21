# Course and stations

This guide describes how the Haul Hop course is defined, built and played: the data that describes it, the five stations and
their mechanisms, how plates and levers are wired to gates, how progress and the finish work, and where the network layer takes
over. Paths are relative to `Assets/Game/`; the namespace is `HaulHop.*`.

## Overview

The course is one data-driven layout. A `CourseSpec` (inside a `CourseConfig` asset) lists stations in order. From it, pure code
(`CourseLayout.Compute`) produces every box of geometry, every marker and every sample of the road. A builder (`CourseBuilder`)
turns that layout into GameObjects under the scene's `CourseRoot`. Mechanisms are not authored by hand: a station shape emits
*markers*, the builder dresses selected markers with mechanism components, and the runtime (`StationsDrive`, `CatapultDrive`,
`CourseFinishLine`) finds those components again by walking the markers.

```
CourseConfig (SO) -> CourseSpec -> CourseLayout.Compute (pure)
    -> pieces + markers + cuts + path samples
    -> CourseBuilder.Rebuild  (children of CourseRoot, terrain, decor)
    -> StationsDrive / CatapultDrive / CourseFinishLine / CargoYard (runtime, host authoritative)
    -> NetStations / NetRoom (Mirror, hand-off to the network)
```

Rules to remember:

- The layout is world space and `CourseRoot` stays at the origin. Everything under `CourseRoot` is thrown away on Rebuild; never
  put your own objects there.
- The same spec always gives the same layout. Both machines of a co-op session compute or rediscover mechanisms in the same
  order, so an index is all the network needs to name a gate or a plate.
- The host simulates; the client only displays what the host reports.

## Course data

| Class | File | Role |
|---|---|---|
| `CourseConfig` | `Scripts/Course/CourseConfig.cs` | ScriptableObject: the `CourseSpec` plus terrain resolution (heightmap, alphamap, pixel error). |
| `CourseSpec` | `Scripts/Course/CourseSpec.cs` | Canyon parameters (wall height range, ledge height, basin floor/water/relief/rim, seed, `Solved`) and the ordered `[SerializeReference]` list of `StationSettings`. `CourseSpec.Horseshoe()` is the shipped course: a start square plus five stations. |
| `StationSettings` | `Scripts/Course/StationSettings.cs` | Abstract base of every station: name key, length, the `ConnectorSettings` road leading into it, and a `RoadProfile`. Measurements are in the station's own frame (x right, z forward from the entry, y up from the entry floor), so lengthening one station only shifts what follows. |
| `CourseRoot` | `Scripts/Course/CourseRoot.cs` | Scene component holding the config, palette, decor set, vehicle sizes and terrain data. It stores the layout hash it was built from, so `IsStale` tells when the config moved on. |
| `CoursePalette` | `Scripts/Course/CoursePalette.cs` | ScriptableObject of materials (sand, rock tones, wood, metal, hazard, water), marker materials (checkpoint, plates), terrain layers, and optional meshes/materials for gate, plate, elevator, lever, seesaw board and post, plank seat rails and checkpoint flag. An empty mesh slot falls back to a plain primitive. |
| `VehicleSizes` | `Scripts/Course/VehicleSizes.cs` | The measured truck and buggy (`VehicleBox`) the rules check the course against. |
| `DecorSet` | `Scripts/Course/DecorSet.cs` | Visual scatter rules (`DecorRule`, `CourseScatter`); decor has no colliders. |

Stations by kind (`StationKind`, one settings class and one shape each, dispatched by `StationShapes`):

`GateTunnel`, `Square`, `HighLedge`, `Ravine`, `Seesaw`, `Mine`. Only `MineSettings.Finishes` is true.

### Rebuild and the stale check

`CourseBuilder.Rebuild(root)` (`Scripts/Course/CourseBuilder.cs`) computes the layout, destroys all children, then creates
groups `Stations` (one subgroup per station), `Bounds`, `Ledges`, `Markers`, then `CourseTerrainBuilder.Build` and
`CourseDecorBuilder.Build`. It finally calls `root.MarkBuilt(layout.Hash)`. The inspector button lives in
`Editor/CourseEditorTools.cs` and `Editor/CourseRootEditor.cs`; it also works in Play. `Editor/CourseValidator.cs` reports an
unbuilt, stale, or rule-breaking course as an error.

### Geometry and terrain

- `StationBuilder` (`Scripts/Course/StationBuilder.cs`) is what a shape draws on. It works in station space and offers
  `Floor`, `Fill`, `Cliff`, `Ledge`, `LedgeClimb`, `Lip` (launch ramp), `Slope`, `Wall` with `WallOpening`s, `Door`, `Cut` (terrain
  cut for a ravine or trench), `Rise`/`Ramp` (floor height changes), `Marker`, `Checkpoints` and `EndWall`.
- Pieces (`CoursePiece`, `PieceKind`: Ground, Block, Wall, Slope, Bound, Water) become scaled cubes with a `BoxCollider`
  (`Bound` has no mesh, `Water` has no collider). Ledge strips are real meshes (`CourseStrips`, `StripMesh`).
- The road is also stored as `PathSample`s every 4 m. `CanyonHeightField` (pure) turns layout plus samples into the heightmap:
  flat road corridor, terraced canyon walls (`CanyonWall`), cuts at ravines. `CourseTerrainBuilder` samples it into the
  `TerrainData`. Steps (`Rise`) add extra path samples so the coarse terrain grid does not poke through floors.
- `CourseSpec.Solved` (default on) builds puzzles "as solved" (gates gone, ramps where mechanisms go) for driving the course
  without mechanisms. Shapes also take a per-station `Working` flag: a non-working station keeps its old stand-in, and its
  markers carry no link, so no mechanism is created. The shipped stations all have `Working` on.

### Rules and limits

`CourseRules.Validate(spec, truck, buggy, limits)` (`Scripts/Course/CourseRules.cs`) and `StationRules`
(`Scripts/Course/StationRules.cs`) return a list of `CourseIssue` (`CourseIssueKind`). Checks include: exactly one finishing
station and it is last; station long enough for its contents (`StationShapes.RequiredLength`); connector length and turn; road
and ledge width; grade; step height against wheel radius; open edges; connector folds; checkpoints present and ordered; plank
sizes equal; plus per-station checks (tunnel stops the truck but passes the buggy, gate fits the truck, plates fit their vehicle
and lie on the road, ramps within grade, gaps bridgeable by planks or jumpable, ledge heights within crane reach and not
jumpable).

`CourseLimits` (`Scripts/Course/CourseLimits.cs`) holds the measured vehicle capabilities the rules compare against: `MaxGrade`,
`MinRoadWidth`, `MinLedgeWidth`, `MinOpenDrop`, `MaxJumpGap`, `MinJumpLanding`, `MaxCraneLift` (highest ledge the crane sets the
buggy on) and `MinUnjumpable` (lowest ledge the buggy cannot jump onto), and `MaxStep(vehicle)`. A ledge must fall between the
two, which is why the buggy ledges are 3 m. If the vehicles change, re-measure and update these numbers; the validator then lists
what no longer fits.

## Markers and the link graph

`CourseMarkerData` (`Scripts/Course/CourseMarkerData.cs`) is the pure record: `MarkerKind`, world position, yaw, radius, size,
station index and `Link`. `CourseMarker` (`Scripts/Course/CourseMarker.cs`) is the same data on a scene object.

`MarkerKind` values: checkpoints (`CheckpointTruck/Buggy`, `MidpointTruck/Buggy`), `PlateTruck/Buggy`, `Lever`, `Gate`,
`Elevator`, `Plank`, `PlankSeat`, `Crate`, `Seesaw`, `LaunchTarget`, `FinishTruck/Buggy`.

**Wiring rule.** A switch (plate or lever) and a mover (gate or elevator) are one pair when they are in the same station and share
the same `Link`. `MechanismGraph.From(markers)` (`Scripts/Stations/MechanismGraph.cs`) builds `SwitchSpec`s (plates, levers) and
`MoverSpec`s (gates, elevators) in marker order; `Wanted(mover, switchesOn)` is true if any of its switches is on;
`IsComplete()` checks that no switch lacks a mover and no mover lacks a switch (`StationsDrive` logs an error otherwise). Markers
with `Link == NoLink` are decoration or anchors and never enter the graph. Finish plates deliberately carry no link.

Link numbers are per station: river gate lever to gate is link 0; high ledge plate to gate is 0 and lever to elevator is 1; mine
gate/plate is 0, elevator/lever is 1, plank seats 2. A new mechanism only needs its own link number in its station.

## The five stations

All five are in `Scripts/Course/<Name>Shape.cs` with settings in `<Name>Settings.cs`; both players' routes are different, and each
station needs both.

1. **River gate** (`GateTunnelShape`, `GateTunnelSettings`). A wall across the road with a high gate in the middle and a low
   tunnel at the side; the tunnel is too low for the truck and fits the buggy. The buggy drives through, steps on the lever disk
   behind the wall, and the gate leaf lifts so the truck can pass. Link 0: `Gate` + `Lever`.
2. **High ledge** (`HighLedgeShape`). A ledge (3 m) along the left, then a cliff across the road. The crane sets the buggy on the
   ledge; the buggy stays on its plate, which holds the gate wall open for the truck (link 0). The buggy climbs the ledge ramp to the
   cliff top, pulls the lever, and an elevator at the cliff foot lifts the truck (link 1).
3. **Ravine** (`RavineShape`). A cut across the road: the buggy jumps from a launch lip (nitro); two piers reach into the gap on
   the truck's side. Planks wait in a walled depot (stack markers, bottom first) whose gate the lever past the ravine opens
   (link 0); the truck carries two planks with the crane into `PlankSeat`s on the piers.
4. **Seesaw** (`SeesawShape`). A cliff across the road with a seesaw before it. The truck drops a crate on the high end; the
   buggy waiting on the low end is thrown to the cliff top (`LaunchTarget`), pulls the lever, and an elevator lifts the truck.
   All markers of the working mechanism share link 0.
5. **Mine** (`MineShape`). Gate wall plus buggy plate (link 0), a trench the truck bridges with two planks (seats, link 2), a
   cliff with elevator and lever (link 1), then the two `FinishTruck`/`FinishBuggy` plates and an `EndWall`. The course ends here.

Every station also emits checkpoints (`StationBuilder.Checkpoints`) and midpoint markers. Typical shape code is short: lay floors,
cut or wall, emit markers. Reading `GateTunnelShape.cs` first is the quickest way in.

## Mechanisms at runtime

`CourseBuilder.CreateMarker` adds the visible part and the component per marker kind:

| Marker | Component (`Scripts/Stations/`, `Scripts/Cargo/`) | Behaviour |
|---|---|---|
| `PlateTruck/Buggy` | `MechanismPlate` (`ISwitchView`) | A disk that shows pressed or not; only added when the plate has a link or is a finish plate. |
| `Lever` | `MechanismLever` (`ISwitchView`) | A pivoting arm; angle and swing time from `StationsConfig`. |
| `Gate` | `MechanismLift` | Kinematic leaf that lifts `GateLift` (4.8 m) when open. |
| `Elevator` | `MechanismLift` (`carries`) | Kinematic platform with smoothstep travel; only what is under it blocks it. |
| `Seesaw` | `MechanismSeesaw` | Kinematic board tipped by `SetTip`; marker radius carries the rest angle. |
| `PlankSeat` | `PlankSeatView` | Frame that lights when letting go would seat a plank. |

The pure rules (all unit tested under `Tests/Stations`):

- `PlateRule.Pressed`: vehicle middle inside the plate radius from above and between `PlateMinHeight` and `PlateMaxHeight`
  above the plate top. A vehicle hung from the crane or on the road below does not count. Only the plate's own vehicle counts.
- `SwitchHold`: keeps a switch on for `HoldSeconds` after weight leaves, so a bouncing buggy does not stutter the gate.
- `LeverRule`: a lever toggles each time the buggy enters; it must leave to pull it back. `SwitchSpec.Latching` marks levers.
- `MoverRule`: moves a gate or elevator toward open/shut over its travel time; something in the way stops it shutting but never
  opening.
- `SeesawRule`: a crate on the high end for `CrateSettleSeconds` starts the tip; the step a resting board begins to tip is the
  launch. After `SeesawHoldSeconds` without a crate it returns over `SeesawReturnSeconds`. `SeesawZones` defines the low and high end
  zones in the board's frame.
- `LaunchRule.Velocity`: the velocity that sends the buggy from its spot over an apex to the target, matching the physics step.

All tuning numbers live in the `StationsConfig` asset (`Stations/Stations.asset`).

**Host driver.** `StationsDrive` (`Scripts/Stations/StationsDrive.cs`) collects linked markers and their components, builds the
`MechanismGraph`, and in `Step(now, dt)` computes plate states, lever states, then moves each mover. `CatapultDrive` runs the
seesaws: it watches crates (`CargoBody` of kind `Crate`) on the high end and throws the buggy when the board starts to tip, then
holds the buggy on the calculated path for `LaunchGuideSeconds`.

### Cargo: planks and crates

`Scripts/Cargo/`: `CargoBody` (a loose rigidbody of `CargoKind` Plank or Crate, with `CargoConfig` masses and fall depth),
`ICargo`, `CargoHomes` (one home per plank marker and per linked crate marker, plus the list of seats, both in marker order),
`PlankSeatRule` and `SeatCapture` (how near and how aligned a released plank must be, 180-degree symmetric), `PlankSeatView`, and
`CargoYard` (host side: fetches fallen cargo back home, and when a released plank is within capture of a free seat, slides it in
and locks it for good). The crane's pick-up rules are in `Scripts/Crane/`. Because the crane cannot set a long plank on its
seat, the seat deliberately captures generously and the plank slides the last bit. Cargo objects live in the scene outside
`CourseRoot` (they need stable network identity); the course only supplies homes and seats, and the counts must match (`CargoYard`
logs an error otherwise).

## Checkpoints and progress

`CourseCheckpoints` (`Scripts/Drive/CourseCheckpoints.cs`) gathers each vehicle kind's checkpoints from the layout: one entry
checkpoint per station plus midpoints, ordered along the course. `Reached` returns the furthest checkpoint reached (entry
checkpoints count when on the road of their station and not fallen; midpoints when the vehicle is past them inside the station and
not far below). `Fallen` is true when a vehicle is well below the road. `Spawn` gives the pose to put it back.

`CourseProgress` (`Scripts/Drive/CourseProgress.cs`) tracks one furthest checkpoint per vehicle, never going back.
`StationsCleared` counts stations whose next entry both vehicles have passed (the last station is never counted); `Restore(station)`
puts both at a station entry for a resumed run. In co-op `CourseRespawn` (`Mirror/CourseRespawn.cs`) wraps it as `IRespawn`.
Plates and gates are not latched across respawns: there is no per-station reset.

## Finish and run timer

- Finish plates are `FinishTruck`/`FinishBuggy` markers in the last station, without a link. `CourseFinishLine`
  (`Scripts/Stations/CourseFinishLine.cs`) implements `IFinishLine` and finds the two plates; `Plates` is a two-bit mask for the
  client's lights.
- `FinishRule` (pure): both vehicles on their plates for `FinishHoldSeconds` (1 s) ends the course; either leaving resets the
  timer; once finished it stays finished.
- `RoomPhase` (`Scripts/Network/RoomPhase.cs`): `Waiting`, `Running`, `Finished`. `RoomPhaseRule.Of` gives Running only when the
  client is seated and ready.
- `RunClock` (`Scripts/Network/RunClock.cs`) counts only while the phase is `Running`; it stands still while waiting and once
  finished. `RunTimeFormat.Of` renders `m:ss.f`.
- On `Finished` the host stops driving (vehicles and crane park through the same path as `Waiting`), resets the saved campaign
  so the next run starts over, and the result panel (`Scripts/Pause/FinishPresenter.cs`) shows the time with one button back to
  the menu.

## Hand-off to the network layer

The mechanisms never see Mirror; `Mirror/` composes them:

- `CourseCoopScope` registers `CourseRoot`, `StationsConfig`, `StationsDrive`, `CatapultDrive`, `CourseRespawn`,
  `CourseFinishLine` (as `IFinishLine`) and the `NetStationsDrive` entry point.
- `NetStationsDrive` (`Mirror/NetStationsDrive.cs`): on the host, `FixedTick` runs `StationsDrive.Step` and
  `CatapultDrive.Step`, then `NetStations.Publish`; on a client, `Tick` calls `StationsDrive.View` with the received state.
- `StationsPacking` (`Scripts/Stations/StationsPacking.cs`): the whole mechanism state is one byte array, one bit per switch then
  one byte (0..255 open fraction) per mover. `NetStations` (`Mirror/NetStations.cs`) sends it as a single `SyncVar`. There is
  no network object per gate, because Rebuild recreates the children and identities would be lost. The client does not
  recompute; it moves each mover toward the host's fraction at twice the host's speed.
- Elevator platforms and seesaw boards are moved on the client by `NetworkTransformUnreliable` components on the room object, so
  they are drawn from the same moment as the vehicles on top of them. `NetStations.Bind(lifts, boards)` targets them when the
  scene starts and logs an error if the counts do not match the course.
- `NetHostDrive` (`Mirror/NetHostDrive.cs`) owns the phase and the `RunClock`: it steps the finish line while running, sets
  finished, advances and saves campaign progress from `CourseRespawn.StationsCleared`, and publishes phase, elapsed time and finish
  plates through `NetRoom`. Cargo is handled by `NetCargoDrive` and `NetCargo` (host places and seats, both machines light seat
  frames from plank positions, so no seat state is sent).

Host/client mapping depends on marker order: index N of the switches, movers, lifts, boards, plank homes and seats is the same on
both machines because all are enumerated in layout marker order.

## Adding a station or mechanism

New station:

1. Add a value to `StationKind` and a `FooSettings : StationSettings` (override `Kind`; `Finishes` only for the last).
2. Write `FooShape.Build(settings, builder)` and `RequiredLength`, and register both in `StationShapes`.
3. Add the station to `CourseSpec.Horseshoe()` (or your own spec) with a connector.
4. Add checks to `StationRules.Check` (and new `CourseIssueKind`s if needed); extend `CourseTestHelper`-based tests in
   `Tests/Course/` (each shape has a `*ShapeTests.cs`).
5. Emit checkpoints and midpoints so progress and respawn work; run Rebuild.

New use of an existing mechanism: emit the plate/lever and gate/elevator markers with the same `link` in your shape. Nothing in
the runtime needs to change; the graph, drive, packing and network pick them up in marker order. If a scene-side count changes
(elevators, seesaws, planks, crates, plank seats), the network room's sync components and cargo objects must be updated too, or
the startup error logs will say so.

New mechanism type: add a `MarkerKind`, a component in `Scripts/Stations/`, a case in `CourseBuilder.CreateMarker`, handling in
`MechanismGraph`/`StationsDrive`, a pure rule with tests, and extend the packing or a transform sync if the client must see it.

## Tests

`Tests/Course/` covers layout, rules, validator, height field, scatter, each shape and the solved state; `Tests/Stations/` covers
the plate, hold, lever, mover, seesaw, zones, launch, finish, graph and packing rules; `Tests/Cargo/` covers seats and yard;
`Tests/Network/` covers `RoomPhaseRule`, `RunClock` and the campaign. Tuning changes belong in the config assets; geometry changes
should be validated with `CourseRules` before the course is rebuilt and played.
