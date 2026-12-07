# NEON STRIKE: Survival Arena

A Unity 6 / C# third-person arcade survival vertical-slice starter project targeting Windows and WebGL.

## Important scope note
This is a source-complete starter project with gameplay systems, documentation, build instructions, and an Editor scene generator. It is **not a precompiled Windows executable or WebGL deployment**: those must be built in Unity on a machine with the Unity Editor and the required platform modules installed. Art, animation, VFX, and final audio are represented by simple prototype primitives/placeholders.

## Requirements
- Unity 6 LTS (6000.x recommended)
- Universal Render Pipeline (URP)
- AI Navigation package (`com.unity.ai.navigation`)
- Input System package (`com.unity.inputsystem`) is optional; this starter uses Unity's built-in Input Manager axes/buttons for broad keyboard/gamepad compatibility.
- Windows Build Support (IL2CPP) and WebGL Build Support modules for the respective builds.

## Quick start
1. Install Unity Hub and Unity 6 LTS.
2. Create/open this folder as a Unity project.
3. Let Package Manager resolve `Packages/manifest.json`.
4. In **Edit > Project Settings > Player > Active Input Handling**, choose **Both** or **Input Manager (Old)**.
5. Open **Tools > NEON STRIKE > Generate Prototype Scenes**.
6. The tool creates `Assets/Scenes/Level1.unity`, `Level2.unity`, and `Level3.unity`, plus a basic player, camera, arena, collectibles, enemies, a two-phase-health Overlord boss in Level 3, exit triggers, and HUD.
7. Open Level1 and press Play.
8. For NavMesh: select the arena floor, mark it Navigation Static / add it to the AI Navigation NavMeshSurface, then bake. If the optional AI Navigation package is not present, install it using Package Manager.
9. Add all three scenes to **File > Build Profiles > Scene List** in campaign order.

## Controls
- Move: WASD / left stick
- Look: mouse / right stick
- Jump: Space / gamepad south button
- Attack: left mouse / gamepad right trigger
- Dash: Left Shift / gamepad east button
- Interact: E
- Pause: Escape / gamepad Start

Gamepad mappings vary by controller and OS. The starter maps movement to the standard Horizontal/Vertical axes and uses common joystick button indices for jump, dash, and attack. Mouse look is enabled by default; for full right-stick camera look, add a `RightStickX` axis in Project Settings > Input Manager and wire it into `PlayerController`. Verify button indices on your target controller.

## Project layout
- `Assets/Scripts/Player`: movement, camera, combat, health
- `Assets/Scripts/Enemies`: NavMesh state machine
- `Assets/Scripts/World`: collectibles, checkpoints, exits
- `Assets/Scripts/Systems`: save data, pooling, game flow, audio, settings
- `Assets/Scripts/Data`: ScriptableObject definitions
- `Assets/Scripts/UI`: HUD and pause/menu handling
- `Assets/Editor`: prototype scene generator
- `Docs`: GDD, six-week plan, playtest report template, performance checklist, cut-mechanic rationale

## First-run setup
- Create a `GameConfig` asset: **Assets > Create > NEON STRIKE > Game Config**.
- Assign it to `GameManager` in each scene (or let the generated scene use defaults).
- Bake a NavMesh after the scene generator creates the levels.
- Ensure the player has a CharacterController, PlayerHealth, PlayerCombat, and PlayerController.
- Ensure each enemy has a NavMeshAgent, EnemyAI, and PlayerHealth.
- For a real production build, replace primitive geometry with licensed/owned models, add animation controllers, polish VFX/audio, and conduct device testing.

## Build: Windows
1. Install Windows Build Support (IL2CPP) in Unity Hub.
2. File > Build Profiles > Windows.
3. Add Level1, Level2, Level3 in that order.
4. Set architecture to x86_64 and scripting backend to IL2CPP for release.
5. Build to `Builds/Windows/NEON_STRIKE.exe`.

## Build: WebGL
1. Install WebGL Build Support in Unity Hub.
2. File > Build Profiles > Web.
3. Add the same three scenes in order.
4. Use IL2CPP; set compression to Brotli or Gzip according to hosting support.
5. Build to `Builds/WebGL`.
6. Host on a static web server configured for Unity WebGL MIME types and compression headers. Do not open `index.html` directly from the file system.

## Save data
Progress and high scores are stored as JSON in `Application.persistentDataPath/neon_strike_save.json`. The save is local to the device/browser profile. WebGL persistence depends on browser storage and may be cleared by the user.

## GitHub
Initialize Git in this folder, commit the project, and push to a new GitHub repository. Keep large generated build folders and Unity's `Library/` out of Git; see `.gitignore`.

## Known prototype limitations
- Placeholder primitive visuals; no final character/enemy art or animation.
- Audio clips are placeholders and must be assigned.
- The prototype scene generator does not bake NavMeshes automatically.
- Gamepad mappings use legacy Input Manager defaults and may require adjustment for a specific controller.
- Performance target is a profiling goal, not a measured guarantee. Profile on the actual target laptop.
