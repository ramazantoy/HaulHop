# UI and Audio

A developer guide to Haul Hop's interface and game audio. The framework modules underneath are documented separately and
are not repeated here: [Audio](../../Framework/Documentation~/Audio.md), [Input](../../Framework/Documentation~/Input.md),
[Localization](../../Framework/Documentation~/Localization.md) and [Settings](../../Framework/Documentation~/Settings.md).

## Overview

- The interface is **UI Toolkit** (UXML + USS) driven by plain C# presenters. There is no uGUI canvas.
- Each scene that shows UI has a `UIDocument` using one shared panel (`Assets/Game/UI/HaulHopPanel.asset`, Scale With Screen
  Size 1920x1080, match 0.5). The theme `HaulHopTheme.tss` imports Unity's default theme plus `Base.uss`.
- Screens are not scenes. The menu is one document; the co-op scene has a gameplay-overlay document (`ControlHints.uxml`), a
  pause document (`Pause.uxml`) and the loading screen's own document.
- Presenters are VContainer entry points registered by the scene's scope (`Scripts/Menu/MenuScope.cs`,
  `Scripts/Pause/PauseInstaller.cs`, `Assets/Game/Mirror/NetLabScope.cs` for the in-game HUD).
- Audio goes through the framework's `ISounds`, `ISoundEmitters` and `IMusic` with `SoundCue` assets; the game adds a mixer
  (`Assets/Game/Audio/GameMixer.mixer`) and four volume channels in `Scripts/AudioChannels.cs` (Master, Music, SFX, UI).

## Folder map

| Path | Holds |
|---|---|
| `Assets/Game/UI/Base.uss`, `HaulHopTheme.tss` | colour variables (`--hh-*`), shared control styles, theme |
| `Assets/Game/UI/Menu/` | `Menu.uxml`, `Menu.uss`, `SettingsConfig.asset`, `CreditsConfig.asset` |
| `Assets/Game/UI/Settings/Settings.uxml` | settings screen, a template shared by the menu and pause documents |
| `Assets/Game/UI/Pause/Pause.uxml` | pause menu, link-lost, partner-left and finish dialogs |
| `Assets/Game/UI/Hints/` | in-game overlay: control hints, run timer, ping, waiting and link notices |
| `Assets/Game/UI/Loading/`, `Debug/` | loading screen, development vehicle HUD |
| `Assets/Game/UI/Prompts/` | button-prompt sprites (Xbox, PlayStation, Keyboard, Mouse) and `PromptIcons.asset` |
| `Assets/Game/UI/Sprites/`, `Backgrounds/`, `Fonts/` | hand-drawn plates, icons, backgrounds; Bungee and Rubik fonts |
| `Assets/Game/Scripts/UI/` | the UI stack, focus rules, prompt bar, in-game HUD notices |
| `Assets/Game/Scripts/Menu/` | menu, settings, credits, lobby and friends panels, menu sounds |

## Look and feel

- Style is a hand-drawn paper look: dark label plates with stitched edges (`Plate_Button_A/B/C`), torn-paper panels
  (`Paper_Panel`, `Paper_Card`), pencil lines. Sprites are white or grey and tinted from USS with
  `-unity-background-image-tint-color`, so colours live in `Base.uss` variables (`--hh-bg`, `--hh-paper`, `--hh-accent`,
  `--hh-teal`, `--hh-rust`, ...). Yellow is the single focus colour.
- Titles use Bungee, body text Rubik (OFL, licences next to the fonts). Fonts are dynamic TextCore assets, so playing in the
  Editor adds glyphs to the `*_SDF.asset` files; expect those to show up in a diff.
- Unity's default theme overrides hover and focus on buttons, dropdowns and sliders. `Base.uss` resets those, sometimes by
  doubling a class (`.a.a`) to win specificity. Do not write slider rules against the generic `.unity-base-slider__*`; scrollers
  contain sliders too. A sprite with 9-slice borders ignores `background-size` and `background-position`.
- Mouse hover moves focus (`Scripts/Menu/HoverFocus.cs`), so mouse and gamepad share one highlight and there is no separate
  hover style.

## Panels and the UI stack

Files: `Scripts/UI/IUiPanel.cs`, `UiStack.cs`, `UiStackHost.cs`, `FocusRules.cs`.

- A panel implements `IUiPanel` (`Root`, `Kind`, `DefaultFocus`, `Prompts`, `Show`, `Hide`, `SetInteractable`, `Back`,
  `OnClosed`). The panel shows and hides itself; `UiStack` (pure C#) decides when.
- `UiPanelKind.Screen` replaces the panel below, which is hidden (settings, credits, lobby). `UiPanelKind.Modal` opens over
  it, the one below stays visible but is made non-interactive (quit prompt, friends list, pause dialogs).
- `Push` remembers the focused element of the panel below; `Pop` returns focus there if it is still inside that panel and
  enabled, otherwise to the panel's `DefaultFocus`. Panels receive `Show(null)` and choose their own default focus.
- Back (Esc, gamepad B) is a `NavigationCancelEvent` on the panel root, listened to by `UiStackHost`. A panel's `Back()`
  returns `UiBack.Pop` or `UiBack.Handled`; the bottom panel is never popped, so Back on the main menu asks to quit. Events
  coming from outside the document (a dropdown popup) are ignored, so Back closes the popup first.
- With no focus, the first direction key lands on the top panel's `DefaultFocus` (`UiStackHost`, `HoverFocus`). A screen that
  is hidden never takes focus.
- Screen transitions are USS classes: `screen--hidden` (opacity and scale, 0.18 s) then `screen--gone` (`display: none`).
  Opening removes `gone` immediately and `hidden` one frame later, because a transition does not run out of `display: none`.
- The stack holds the `Menu` input mode while it is open and releases it when empty or disposed.

## Input modes

`Scripts/InputModes.cs` defines the modes; only the input mode service touches action maps and the cursor (see Input.md).

| Mode | Map | Cursor | Used for |
|---|---|---|---|
| `Menu` | UI | free | menu scene, UI stack open |
| `Paused` | UI | free | layered over everything while the game is paused |
| `Gameplay` | Gameplay | free | playing state |
| `Drive` (and `Fly`) | Gameplay | locked | driving with the chase camera, free camera |

The Gameplay modes leave out the UI map on purpose, so stick and A do not move UI focus while driving. Scene loads force
input mode None.

## Gamepad navigation and button prompts

- Navigation uses UI Toolkit's own focus ring. Extra UI-map actions: `TabPrevious` (LB/Q), `TabNext` (RB/E), `Defaults`
  (Y/R). Submit is A/Enter, Back is B/Esc, generic gamepad paths so Xbox and PlayStation pads behave alike.
- Prompts live in `Scripts/UI/Prompts/`. `UiPromptBar` shows the top panel's `Prompts` (`UiPrompt`: action plus label).
  `PromptFamilyRule` picks Xbox, PS4, PS5 or keyboard from the active device; `PromptIconResolver` finds the control from the
  binding's `effectivePath`, so rebinding is reflected; `PromptIcons.asset` maps family and control to a sprite. Icons are
  Kenney Input Prompts (CC0).
- Keyboard layout is honoured (a key is shown by the character it types, so AZERTY works). On keyboard and mouse only prompts
  flagged `OnKeyboard` appear (tabs, Defaults); Select and Back are obvious there.
- A new input device must stay active for `PromptIcons.DeviceHoldSeconds` before the bar switches (`DeviceDebounce`), to avoid
  flicker from controllers that also look like a keyboard to Steam Input. `Game.Steam/SteamInputRawPadSuppressor` disables the
  raw PlayStation device while Steam Input provides a virtual pad.
- `PromptIconView` is shared by the prompt bar and the in-game control hints.

## Settings screen

Files: `Scripts/Menu/SettingsPresenter.cs`, `SettingsTab.cs`, `SettingsPageFocus.cs`, `SettingsFormat.cs`, `SettingsConfig.cs`.

- Three tabs: General (language; opens first), Display, Audio. Left/right (or LB/RB, Q/E) change tab and carry focus; Down
  enters the page and Up from the first control returns to the tab.
- Display: window mode (hidden when there is no window), resolution, quality (Low, Medium, High), VSync, FPS limit (disabled
  while VSync is on). Audio: the four channels. Defaults resets only the open tab (language has none).
- The presenter writes through `IDisplaySettings`, `IAudioVolumes` and `ILocaleService` and saves with `SaveGlobal()` when the
  screen closes (framework rules in Settings.md). Slider step is `SettingsConfig._volumeStep`.
- The same `SettingsPresenter` and `Settings.uxml` run in the menu and in the pause menu.

## Credits

`Scripts/Menu/CreditsPresenter.cs`, `CreditsScroll.cs` (pure rule), `CreditsConfig.cs`. The text comes from
`Assets/Game/Credits.txt`, padded top and bottom by the window height so it enters from below and leaves above, then loops.
Speed is `CreditsConfig._scrollSpeed`; mouse wheel and scrollbar are off.

## Loading screen

`Scripts/Loading/LoadingScreen.cs` (`ILoadingScreen`, `ILoadingCurtain`), `UI/Loading/`. It is a child of the root prefab with
its own `UIDocument` (same panel, sort order 100) and fades with a USS class (0.25 s). The scene loader covers and uncovers it.
A scene that still waits (the host, the world) takes `ILoadingCurtain.Hold()` while building and calls
`SetStage(textKey, progress)`; the text key is an entry of the `UI` table. The document root ignores picking when hidden.

## Steam profile

`IPlayerProfile` (name, `Avatar`) is implemented by `Scripts/Steam/SteamPlayerProfile.cs` (Steam) and a mock in the Editor. The
avatar is raw RGBA (`PlayerAvatar`) because `Game.Platform` has no engine reference; `Scripts/Menu/AvatarView.cs` builds and
destroys the `Texture2D`, used by the profile badge and the lobby cards. Without an avatar the badge gets
`profile--no-avatar` and a placeholder icon. Steam loads avatars asynchronously, so the view updates when it arrives.

## Lobby, friends and pause dialogs

- `LobbyPanel` (Screen) and `FriendsPanel` (Modal) are menu panels; the main menu's first button opens the lobby.
- `PausePresenter`, `LinkLostPresenter`, `PartnerLeftPresenter` and `FinishPresenter` (`Scripts/Pause/`) are panels of the pause
  document's own `UiStack`. The pause dim is a hand-made ink-wash sprite (`Dim_Wash.png`) that appears instantly while the card
  animates; link-lost is modal with no Back.

## In-game HUD

All live in the `ControlHints.uxml` document, one presenter each (`Scripts/UI/Hints/`), registered in the co-op scope.

| Element | Class | Notes |
|---|---|---|
| Control hints | `ControlHints`, `ControlHintSets` | left-centre list; content follows the seat (`ISeatSource`): truck shows crane and magnet, buggy shows jump and nitro; actions only, no steering |
| Run timer | `RunTimerNotice` | top corner; reads `IRunTimeSource` (`Network/RunClock.cs`); shown while playing and after finishing, not while waiting for the partner |
| Ping plate | `PingNotice` | bottom right, "Ping 42 ms"; USS classes `ping--good/fair/poor`; hidden while paused |
| Waiting notice | `WaitingNotice` | animated dots while the room waits for the other player |
| Link stalled | `LinkStallNotice` | shown under the waiting plate when the connection stalls |
| Partner paused | `PartnerPausedNotice` | the other player paused |

Plates reuse the menu's stitched label sprites. Control hints and the debug display are hidden while the pause menu is open.

## Localization

Languages: English and Turkish (`Assets/Game/Localization/Locales`, table `UI` with `UI_en` and `UI_tr`). See Localization.md for
the framework side.

- Static text is bound in UXML with a `LocalizedString` binding (`table="UI" entry="<key>"`). Prefer this.
- Text built in code uses the key constants in `Scripts/Menu/UiText.cs` and is rebuilt on `LocaleChanged`.
- Key families: `menu.*`, `settings.*`, `lobby.*`, `friends.*`, `pause.*`, `link.*`, `hint.*`, `hud.*`.
- `Game/Tests` includes a UXML test: every element name used by code exists in the UXML, and every binding and `UiText` key is
  filled for both languages.
- Language is selected only through `ILocaleService`.

## Audio

### Menu music and interface sounds

- `Assets/Game/Audio/MenuAudio.asset` (`MenuAudioConfig`) holds the music, fade times (in 1 s, out 1.5 s), the Focus, Confirm
  and Back cues and the focus-silence window.
- `Scripts/Menu/MenuMusic.cs` starts the music when the menu opens and fades it out under the loading curtain once a scene load
  begins. Gameplay has no music yet.
- `MenuSoundsPresenter` listens on the document root: focus plays Focus, button, toggle or dropdown submit and click play
  Confirm, back buttons and `NavigationCancel` play Back. The cues sit in the UI mixer group and play while paused.
- `UiSoundGate` suppresses the focus sound for focus the code itself moved (menu open, right after a press or pointer-down). Mouse
  hover makes no sound. The pause menu reuses the same config and presenter.

### Cues and emitters

- A `SoundCue` asset (`Assets/Game/Audio/Cues`, vehicle cues in `Cues/Vehicles`) names clips, mixer group, volume and pitch
  ranges. Code plays cues, never clips or mixer group names.
- `ISounds` plays one-shots (`PlayAt` for a position) and is scoped, so a scene's sounds stop with its scope.
- `ISoundEmitters` creates a looping, always-3D emitter bound to a transform. Volume and pitch are changed every frame; emitters
  out of range hold no voice. A one-shot belongs to `ISounds`, not an emitter. Details in Audio.md.
- Channel volumes are `IAudioVolumes` with the channels in `AudioChannels`; add a channel there and a group and exposed
  parameter in the mixer.

### Vehicle sounds and effects

Files: `Scripts/Vehicles/Feel/`.

- `VehicleBody.Feel` (`VehicleFeel`, a plain struct: engine speed, throttle, slip, ground contact, event counters) is the only
  input. For the partner's vehicle the feel arrives over the network and `FeelStaleRule` silences it when the link is stale.
- `VehicleFx` (scene entry point) builds one rig per vehicle that has a `VehicleFxView`; a vehicle without it is silent.
  `VehicleLoops` drives the looping emitters: engine idle and load layers, tyre roll, tyre skid and nitro. `VehicleOneShots`
  answers events (jump, landing and hit); `VehicleParticles` and `Fx/ParticleBurst.cs` (pooled) make landing dust.
- The numbers are pure, tested rules: `EngineVoice` (idle layer fades out and load layer rises with engine speed; coasting
  is quieter than throttle), `SkidRule`, `DustRule`, `HitRule`, `Smoothing` (separate up and down rates).
- Everything tunable is in `VehicleFxConfig` assets, one per vehicle (`Vehicles/Truck.Fx.asset`, `Buggy.Fx.asset`): cues, curves
  over engine speed or speed, and thresholds.
- The engine, tyre, nitro, jump and impact clips in `Assets/Game/Audio/Vehicles` are generated by the project's own synthesis
  script (`.claude/scripts/SynthVehicleFx.py`), not recorded or downloaded, so they carry no licence.

### Crane sounds

`Scripts/Crane/Feel/`: `CraneFeelTracker` turns successive `CraneState` values into speeds (turret, boom, rope) and one-time
events (magnet on and off, grip, release); `CraneFx` plays three loops on the crane's own parts (hydraulics at the turret,
winch at the boom tip, magnet hum on the magnet) and answers events with clicks, clanks and sparks. `CraneFxConfig` holds the
cues and curves. State is identical on both machines, so no extra network traffic is needed.

## How to add

**A panel.** Add its elements to the document's UXML (give them names), implement `IUiPanel` with a presenter that queries the
elements by name, choose `Screen` or `Modal`, set `DefaultFocus` and `Prompts`, register it as an entry point in the scope
(`MenuScope` or `PauseInstaller`) and call `UiStack.Push` to open it. Use `UiBack.Handled` only if the panel consumes Back.
Add a test or name check so a renamed element fails loudly.

**A string.** Add the key to the `UI` table in both English and Turkish. Bind it in UXML with `LocalizedString`; if code builds
the text, add a constant to `UiText` and refresh on `LocaleChanged`.

**A UI sound.** Make a `SoundCue` in the UI mixer group with `PlayWhilePaused`, reference it from `MenuAudioConfig` and play it
from `MenuSoundsPresenter` (or a new presenter), respecting `UiSoundGate` for focus sounds.

**A vehicle or crane sound.** Add the clip to `Assets/Game/Audio/Vehicles`, make a cue in `Cues/Vehicles`, assign it in the
matching `VehicleFxConfig` or `CraneFxConfig`, and drive it from the feel struct through a pure rule with a test. Loops use
`ISoundEmitters`, one-shots `ISounds.PlayAt`. Add credits to `Assets/Game/Credits.txt` for any third-party audio.

**A volume channel.** Add a mixer group with an exposed volume parameter, add the `AudioChannel` to `AudioChannels`, and a slider
row to `Settings.uxml` with its presenter binding.
