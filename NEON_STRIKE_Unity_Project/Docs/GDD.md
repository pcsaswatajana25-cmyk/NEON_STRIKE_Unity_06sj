# NEON STRIKE: Survival Arena — Game Design Document

## High concept
A third-person neon sci-fi arcade survival game. The player enters three increasingly dangerous arenas, gathers energy cores, defeats hostile drones, activates checkpoints, and defeats the Overlord.

## Pillars
1. Immediate, readable movement and combat.
2. Short, replayable 3–6 minute levels.
3. Escalating enemy pressure and clear objectives.
4. Fast restart and persistent score/progression.

## Target player
Players aged 13+ who enjoy accessible arcade action, short sessions, and sci-fi settings. Keyboard/mouse and common gamepads are supported.

## Core loop
Enter arena → navigate hazards → collect required cores → defeat or avoid enemies → activate checkpoint → reach exit → unlock next arena.

## Controls
WASD / left stick move; mouse / right stick look; Space / south button jump; LMB / RT attack; Left Shift / east button dash; E interact; Esc / Start pause.

## Win / lose
Win a level by collecting the required energy cores and reaching the exit. Complete the campaign by defeating the final boss in Level 3. Lose when health reaches zero; respawn at the active checkpoint or level start.

## Levels
- Level 1: Neon Outskirts — 5 cores, 3 basic drones; teach movement and combat.
- Level 2: Cyber Factory — 8 cores, 5 drones; add hazards and faster enemy pressure.
- Level 3: Overlord Fortress — 10 cores, 7 drones; final boss challenge and campaign completion.

## Systems
CharacterController movement; follow camera; melee/short-range energy attack; dash; health; NavMesh enemy state machine (patrol/chase/attack); collectibles; checkpoints; JSON save; ScriptableObject tuning; object pool; HUD/menu/settings/audio.

## Art and audio direction
Dark graphite architecture, cyan/magenta energy accents, high-contrast enemy silhouettes, readable telegraphs, punchy electronic percussion and short combat effects. Prototype uses primitives until final licensed art is integrated.

## Vertical-slice acceptance
A first-time player can understand controls without assistance, complete each level in 3–6 minutes, finish a 15-minute session without a game-breaking bug, and maintain 60 FPS on the agreed mid-range laptop after profiling.
