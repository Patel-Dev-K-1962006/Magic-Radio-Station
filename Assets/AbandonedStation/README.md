# Elm Road - Abandoned Station (Magic Radio prototype v2)

One small level: a closed underground platform with a stopped train, a locked maintenance door,
a collapsed staircase and a vending machine. Nothing looks unusual until you start using the radio.

## Install (2 minutes)
1. Create a new Unity project from the **3D** template (Built-in or URP; Unity 2021.3+ / Unity 6).
2. Drag this zip's **Assets** folder into your project's Assets folder.
3. Wait for the compile. `Assets/Scenes/AbandonedStation.unity` is created automatically
   (or run **Tools > Abandoned Station > Create And Open Scene**). Press **Play**.

Everything (level, textures, sounds, HUD) is generated from code: no art or audio to import.
It uses its own class names/namespace, so it can sit in the same project as the white-room prototype.
If you build the scene by hand: empty scene -> empty GameObject -> add `StationBootstrap`.

## Controls
WASD move, Shift sprint, mouse look, **E / click** interact, Esc frees the mouse.
Radio: **1** Mystery, **2** Tension, **3** Silence, **0** off (pressing the active key again also turns it off).

## The puzzle (spoiler)
The maintenance door needs three symbols. The keypad LEDs match the radio colours:
blue = Mystery, red = Tension, amber = Silence.
- Slot 1 (Mystery / history): an old emblem painted on the brass plaque near the stairs -> Triangle.
- Slot 2 (Tension / danger): a symbol clawed into the wall beside the door -> Cross.
- Slot 3 (Silence / sound): something knocks inside the wall near the door. Count the knocks and look up
  that number on the numbered decal under the keypad -> 3 knocks = Square.
Solution: Triangle, Cross, Square. The HUD journal (top right) records each piece once you notice it.
Other moments: the vending machine stutters and a figure appears in its glass under Mystery (it vanishes when you
turn around), scratches around the door glow under Tension, and Silence ducks the ambience so the wall sounds come through.

## Where to tweak
- Solution / knock count: `StationPuzzle.Solution` (StationPuzzle.cs).
- Clue positions: `StationBootstrap.Clues.cs`. Level geometry: `StationBootstrap.Level.cs`.
- Clue visibility curve: fields on each `StationClue` (far/near/boosted alpha, distances).
- Radio fade speed: `RadioDevice.fadeSpeed`. Sounds: `StationAudio.cs`.

## Performance notes
Materials are cached/shared, static geometry is merged with static batching (toggle on StationBootstrap),
only 6 point lights (1 with shadows), HUD only draws on repaint, clues only touch their material when their alpha changes.
Shaders are found with Shader.Find: play in the Editor (for builds add the shaders to Always Included Shaders).
