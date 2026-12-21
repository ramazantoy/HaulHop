# Vehicles and crane

How the two vehicles and the crane are built and driven. Code lives in `Assets/Game/Scripts/{Vehicles,Crane,Cargo,Drive,Fx}`
(namespaces `HaulHop.Vehicles`, `HaulHop.Crane`), tuning assets in `Assets/Game/Vehicles/`. Pure rules (static classes
and small structs) hold the maths and are unit tested; MonoBehaviours only wire them to Unity physics.

## Overview

| Part | Role | Main classes | Config asset |
|---|---|---|---|
| Truck | 6 t, six wheels (front steers, rear four drive), carries the crane | `VehicleBody`, `TruckCrane` | `Truck.asset`, `Crane.asset` |
| Buggy | 900 kg, four wheels (rear drives), jump, nitro, air control | `VehicleBody`, `BuggyAbilities` | `Buggy.asset`, `BuggyAbilities.asset` |
| Camera | Chase camera behind the active vehicle | `ChaseCamera` | `ChaseCamera.asset` |
| Cargo | Planks and crates the magnet can lift | `CargoBody`, `Magnetic` | `CargoConfig` |
| Feel | Sound and particle contract | `VehicleFeel`, `VehicleFx`, `CraneFx` | `*.Fx.asset`, `Crane.Fx.asset` |

```
input (VehicleInputReader / CraneInputReader)
   |  VehicleControls            CraneControls
   v                                  v
VehicleBody.Drive()            TruckCrane.Operate()
   | Drivetrain, Steering          | CraneRules.Step -> CraneState
   v                               v
WheelColliderWheels  <--carried--  cable joint + grip joint -> Magnetic load
   | TractionControl, AntiRoll       | LoadLevel, swing damping
   v                                 v
VehicleBody.Feel  --------------> VehicleFx / CraneFx (sound, dust, sparks)
```

`VehicleBody` and `TruckCrane` are on the same truck prefab. The buggy is a plain `VehicleBody` with an abilities config. Both
vehicles are listed in a `VehicleRoster` (the scene's vehicles and which one the player drives). The VehicleLab scene
(`Scripts/VehicleLab/VehicleLab.cs`) is the minimal reference for hooking input to `Drive` and `Operate`: the active vehicle
gets the player's controls, every other one gets `VehicleControls.Parked`.

## Vehicle body

`Scripts/Vehicles/VehicleBody.cs`. Requires a `Rigidbody`. On `Awake` it copies mass, centre of mass and a fixed inertia
tensor from `VehicleConfig`, sets interpolation and continuous dynamic collision, and builds the wheels. `Drive(in
VehicleControls)` stores the driver's controls (a jump is latched until the next physics step); `FixedUpdate` runs the
drivetrain, steering, wheels and abilities in that order.

- `VehicleControls` (`VehicleControls.cs`): throttle -1..1 (negative brakes, then reverses), steer, handbrake, jump
  (pressed this frame), nitro (held), park. `VehicleControls.Parked` is the state of a vehicle nobody drives: all wheels brake.
- `VehicleConfig` (`VehicleConfig.cs`, `Truck.asset`, `Buggy.asset`) is the single place for body, wheel layout, suspension,
  drive, traction control, steering, tyre curves and chase-camera distance.
- The inertia tensor is stored in the config and applied with `automaticInertiaTensor = false`, so reshaping the colliders in the
  prefab does not change how the body pitches and rolls.
- Other state: `Carried` (set by the magnet, switches off the buggy's abilities), `Placed` event (the vehicle was teleported:
  `PlaceAt`, `ResetToSpawn`), `Telemetry` (speed, rpm, throttle, steer, grounded wheels, nitro for the debug display).
- Proxy mode: `BecomeProxy()` turns the body kinematic and disables the WheelColliders; the wheel visuals are then placed from
  data sent by the simulating machine (`ShowWheel`, `ShowSteer`, `ShowFeel`, see `ProxyWheel.cs`). Only the host simulates.

## Drivetrain, steering, wheels

Numbers that matter (see `VehicleConfig` tooltips for the full list):

| Setting | Truck | Buggy |
|---|---|---|
| Mass | 6000 kg | 900 kg |
| Drive force (all driven wheels) | 15000 N | 6300 N |
| Top speed forward / reverse | 16 / 5 m/s | 26 / 7 m/s |
| Wheel radius, suspension travel | 0.6 m, 0.5 m | 0.45 m, 0.45 m |
| Spring / damper | 49000 / 5000 | 12000 / 1300 |
| Anti-roll per axle | 40000 | 6000 |

- **Drivetrain** (`Drivetrain.cs`): static `Compute` turns throttle and forward speed into drive, brake and rolling force plus a
  0..1 engine-speed stand-in (`Rpm`) used by sound. Drive force falls off with the square of speed towards the top speed. A
  throttle against the direction of travel brakes; below `StopSpeed` (0.5 m/s) it drives the other way instead.
- **Steering** (`Steering.cs`): the target angle shrinks from `SteerAngle` (about 30 degrees) to `SteerAngleAtMaxSpeed` (12) with speed,
  and the wheels move toward it at `SteerSpeed` degrees per second.
- **Wheels** (`WheelColliderWheels.cs`): one Unity `WheelCollider` per `WheelSpot` (position, steers, driven, handbrake),
  created at runtime as children named `WheelCollider N`. The collider centre is the top of the suspension; the wheel hangs
  `Travel` below it. Forward and sideways friction come from two `WheelFriction` curves in the config. Engine force is split
  evenly over driven wheels, then scaled per wheel by traction control. The handbrake locks the wheels flagged as handbrake wheels
  and multiplies their sideways stiffness by `HandbrakeSideGrip` (0.35). Substeps are raised (12 below 5 m/s, 15 above).
  `UpdateVisuals` copies `GetWorldPose` onto the wheel meshes ("Wheel i" transforms listed in `VehicleBody`).
- **Traction control** (`TractionControl.cs`): per driven wheel. When forward slip exceeds `TractionSlip` (0.3) and the wheel
  surface outruns the ground by more than `TractionMinOverrun` (1 m/s), the wheel's share of engine force is cut at
  `TractionCut` per second per unit of excess; it recovers at `TractionRecover` per second while gripping. The overrun test
  matters: at a crawl the slip ratio is noise and cutting on it stalls hill starts. `TractionCut = 0` disables it.
  Without it the light buggy rear wheels spin up to the tail of the friction curve and accelerate slowly.
- **Anti-roll** (`AntiRoll.cs`): `Axles` pairs a left and right wheel at the same body Z; `Force` is the compression difference times
  `AntiRoll`, applied up on one wheel and down on the other, along the body's up axis.

Why WheelColliders: a custom raycast suspension was built and compared in the lab; its grip zeroed sideways speed in a single
step and felt artificial, while the WheelCollider slip curves gave natural slides. The raycast code was removed.

## Buggy abilities

`BuggyAbilities.cs` (plain class owned by `VehicleBody`, only created when an abilities config is assigned), config
`BuggyAbilitiesConfig` / `BuggyAbilities.asset`.

| Ability | Class | Rule | Key numbers |
|---|---|---|---|
| Jump | `JumpCharge` | needs `JumpMinGroundedWheels` (2) on the ground, then a cooldown; adds upward velocity | 7 m/s, 1 s |
| Nitro | `NitroTank` | drains while held, refills after a pause; needs a minimum to start so it does not stutter | +7000 N, +8 m/s top speed, 2.5 s tank, 5 s refill |
| Air control | `AirControl` | after `AirDelay` off the ground throttle pitches and steer yaws; spin is pulled toward the asked rate, roll untouched | 150 / 120 deg/s |

While `VehicleBody.Carried` is true (hanging from the crane) jump, nitro and air control are off; the tank still refills.
Jump and nitro are counted for the feel contract (`JumpCount`).

## Chase camera

`ChaseCamera.cs` (`ILateTickable`, config `ChaseCamera.asset`). Distance and look height come from the vehicle's `VehicleConfig`
(`CameraDistance` 9 m, `CameraLookHeight`). Look input (mouse or right stick) orbits; after `ReturnDelay` (1.5 s) without input it swings
back behind the vehicle. A sphere cast of `CollisionRadius` keeps the camera out of walls and never closer than `MinDistance`.
`Follow(vehicle)` re-targets when the player switches vehicle; moving rigidbodies do not push the camera in.

## Input

Actions live in the Gameplay map of the project's input asset and are read once per frame by plain readers that implement
`IVehicleInput` / `ICraneInput`.

- `VehicleInputReader`: `Gameplay/Throttle`, `Steer`, `Handbrake`, `Jump`, `Nitro`.
- `CraneInputReader`: `Gameplay/CraneYaw`, `CraneBoom`, `CraneWinch`, `Magnet`. The magnet toggle uses `WasPressedThisFrame`.
- The magnet button shares its binding with the buggy's jump on purpose: each vehicle only reads its own actions, and only the active
  vehicle receives controls.
- Mode and cursor handling belong to the input mode service (`InputModes.Drive`), not to these classes.

## Crane

`Scripts/Crane/`. The crane is split so the simulation can be authoritative on one machine:
`CraneControls` (command) -> `CraneRules.Step` (pure) -> `CraneState` (yaw, pitch, cable length, magnet on) -> `TruckCrane`
(joints and grip, simulation side) and `TruckCrane.Present` (turret and boom poses, view side).

- **State and rules**: `CraneRules.Step` is deterministic. Yaw wraps to -180..180, pitch and cable length are clamped by
  `CraneLimits` (built from `CraneConfig.Limits`). `MagnetOn` flips when the toggle is pressed.
- **Geometry**: `CraneReach` computes the boom tip from the turret foot, boom pin and boom head offsets measured on the prefab at
  `Awake`. The tip child is counter-rotated so the cable leaves plumb at any boom pitch.
- **Platform and boom**: `_turret` and `_boom` transforms rotate from the state. The boom itself has no collider.
- **Rope / cable joint**: the magnet is its own `Rigidbody`, unparented from the truck on `Awake`, hung from the tip by a
  `ConfigurableJoint` whose linear motion is Limited to the current cable length. It can go slack but never stretch, so swinging
  comes for free from physics. The joint is added in `TruckCrane.Awake`.
- **Magnet and grip**: with the magnet on and nothing held, `Grab` overlaps a sphere (`MagnetRadius`, 0.6 m) at the magnet face,
  keeps `Magnetic` bodies that can be held (`CanHold`), and `MagnetPick.Nearest` picks the closest point within `MagnetAngle` (60
  degrees) of straight down. A `FixedJoint` connects magnet and load. Turning the magnet off or placing the load or truck
  elsewhere (`Placed`) destroys the grip immediately, because a deferred destroy lets the joint live one physics step and
  throws the truck.
- **`Magnetic`**: marks a body as holdable. For a vehicle it sets `VehicleBody.Carried`; for cargo it sets `CargoBody.Held`. Planks
  already seated in their slot (`Seated`) cannot be picked up again.
- **Swing damping**: while the cable is taut, horizontal velocity of the magnet and load relative to the boom tip is damped
  (`SwingDamping`, 0.6) so a load can be set down. Damping is relative to the tip, not the world, so driving does not drag the
  load behind.
- **Cable drawing**: purely visual (`CraneRope`, `RopeShape`, `RopeSway`). A `LineRenderer` follows a parabola when the cable is slack
  and a delayed sway in the middle; it does not touch physics.

Motion numbers (`Crane.asset`): turret 40 deg/s, boom 20 deg/s between 14 and 60 degrees, winch 1.5 m/s between 0.35 and 9 m
of cable, magnet 150 kg. Magnet body uses 30 solver iterations; joints use mass scale 1 to avoid jitter under a heavy load.
Reach is limited: at the highest boom (60 degrees) the tip is about 7 m above the ground, measured in the lab.

## LoadLevel (cargo kept level)

`LoadLevel.cs` is a pure function that returns an angular acceleration; `TruckCrane.LevelLoad` applies it every physics step
as `ForceMode.Acceleration`, so it is mass independent. It only acts on cargo (`Magnetic.IsCargo`), never on a carried vehicle,
and only on the simulating machine.

- Pulls the load's up toward world up (`LoadLevelStiffness`, 80) and damps its spin (`LoadLevelDamping`, 12).
- For a plank (`IsPlank`) it also pulls the long axis toward the truck's heading or its opposite, whichever is closer
  (`PlankHeadingStiffness`, 36). Crates have no heading and are only levelled.
- Why: a long plank lifted off-centre swings like a pendulum, tilts tens of degrees and drifts in yaw, so it cannot be laid into
  its seat (`PlankSeatRule`, `PlankSeatView`, `SeatCapture` in `Scripts/Cargo/`). Measured with this in place: tilt dropped from
  15-69 degrees to 1-18.

## Ring indicator

`MagnetDropMarker.cs`: a `LineRenderer` ring (`MarkerRadius` 0.8 m) drawn on the first surface under the magnet, ignoring the
truck, magnet and load. It is shown only when the crane is in use (magnet on, or cable paid out more than 0.1 m beyond
the minimum) and tinted with a `MaterialPropertyBlock`: white = magnet off, yellow = on and empty, green = holding. Colours and
sizes are in `CraneConfig`. It exists because players pressed the magnet button while it hung just out of reach and got no feedback.

## Colliders in prefabs

Vehicle colliders are authored by hand in the prefabs (`Vehicles/Prefabs/Truck.prefab`, `Buggy.prefab`) under a `Colliders`
child: box, capsule and sphere primitives, nothing generated at runtime.

- Chassis: an upper box, a lower box and capsules along the lower edges (the chamfer). The truck cab is two stepped boxes; the buggy
  has a roll-cage box.
- Each wheel has a sphere "bumper" at the top of its suspension with radius 0.9 x wheel radius, moved sideways so its outer edge
  touches the wheel's outer face. A `WheelCollider` only casts a ray downward and would pass through a step face; the bumper stops
  it and rolls the vehicle up low steps.
- All solid colliders use `Vehicles/VehicleShell.asset` (friction 0.1, Minimum combine) so the body slides along walls.
- Keep the chassis underside where it is: lowering it reduces ground clearance and breaks measured climb limits (truck about 0.6 m,
  buggy about 0.3 m for driving up a step).
- The crane boom and turret have no colliders. The magnet has a `BoxCollider` (its underside is the holding face) and ignores all
  colliders of its own truck (`Physics.IgnoreCollision` in `TruckCrane.Start`).
- Because the inertia tensor is fixed in the config, editing colliders does not change handling. A test checks that colliders are
  primitives, use the shell material and fit inside the body mesh (`VehicleColliderFitTests`).

## Vehicle feel (sound and effects contract)

`Scripts/Vehicles/Feel/`. `VehicleBody.Feel` returns a `VehicleFeel` struct, and that is all sounds and particles know about a
vehicle: speed, throttle, rpm, worst tyre slip (0..1), grounded-wheel bit mask, boosting, nitro level, parked flag, and counters for
jumps, landings and hits plus the landing and hit speeds. On the simulating machine it is computed from physics; on a proxy
it comes from the network (`FeelPacking`) with speed taken from how the body moves (`ProxySpeed`) and rpm recomputed from speed and
throttle. Consumers cannot tell which. Events are 3-bit counters (`FeelCounter`): a changed count means the event happened.

- Rules (pure, tested): `EngineVoice` (idle and load layers from rpm and throttle), `SkidRule`, `DustRule`, `HitRule` (intensity
  from landing or hit speed), `Smoothing` (separate rise and fall rates), `FeelStaleRule` (a proxy idles when the link is not
  OK).
- `VehicleFx` (entry point) finds a `VehicleFxView` on each vehicle (emitter and particle anchors; without one the vehicle is
  silent), then drives loops (`VehicleLoops`, attached to the vehicle through `ISoundEmitters`), one-shots (`VehicleOneShots`,
  `ISounds.PlayAt`) and dust (`VehicleParticles`, pooled `ParticleBurst` prefabs in `Vehicles/Fx/`).
- Config per vehicle: `Truck.Fx.asset`, `Buggy.Fx.asset` (`VehicleFxConfig`, curves of rpm or speed to volume and pitch, squeal
  thresholds, hit thresholds). Crane: `CraneFxConfig` / `Crane.Fx.asset`, referenced from `TruckCrane.Fx`.
- `CraneFx` follows the same idea: `CraneFeelTracker` turns consecutive `CraneState` values into 0..1 motion speeds (turret and boom,
  cable) and one-shot events (magnet on/off, load grabbed/released). Hydraulic loop sits at the turret, winch loop at the boom tip,
  magnet hum on the magnet; sparks spawn on grab.
- The crane hydraulic pitch rises with speed and drops while a load is held (see `CraneFxConfig`).
- Both `VehicleFx` and `CraneFx` need an `ILinkSource` (connection quality) so a client can fall back to idle when the host
  link degrades.

## Related code

- `Scripts/Drive/` (`CourseProgress`, `CourseCheckpoints`, `CourseDriveConfig`): checkpoints and progress along the course;
  bookkeeping only.
- `Scripts/Cargo/` (`CargoBody`, `CargoKind`, `CargoYard`, `CargoHomes`, `PlankSeatRule`): the carried bodies and their seats.
- `Scripts/Fx/ParticleBurst.cs`: pooled one-shot particle prefab used by dust and magnet sparks.
- Tests: `Assets/Game/Tests/Vehicles/` and `Assets/Game/Tests/Crane/`.

## Tuning notes

- Change feel in the config assets, not in code. Drive force, top speed, spring, damper and friction curves are the usual levers.
- Keep `TractionSlip` below the forward friction curve's extremum slip, or the control never engages before the wheel falls off the
  curve.
- If a load jitters or the truck is thrown when picking up, check the joint mass scales and the solver iterations on the magnet
  first.
- When vehicle prefabs are regenerated, hand-edited `Colliders` must be carried over; they are the source of truth.
