# Six-Week Production Plan

| Week | Work | Exit criteria |
|---|---|---|
| 1 | GDD, Unity project, URP, input, movement, camera, graybox arena | Player can move, jump, dash and look smoothly |
| 2 | Combat, health, enemy NavMesh state machine, basic audio hooks | Enemies patrol, detect, chase and attack; combat loop works |
| 3 | Three level layouts, collectibles, checkpoints, level exits, difficulty tuning | All three levels playable with 3–6 minute target pacing |
| 4 | HUD, menus, pause, settings, JSON save/high score, ScriptableObjects, pooling | Complete progression and settings flow; save/load verified |
| 5 | Windows build, WebGL build, profiling, playtest with five players | Builds run; top three bottlenecks measured and addressed |
| 6 | Regression, bug fixing, polish, report, gameplay capture, GitHub release | 15-minute test passes; release candidate and documentation ready |

## Suggested daily cadence
- Monday: sprint planning and risk review
- Tuesday–Wednesday: implementation
- Thursday: integration and playtest
- Friday: bug triage, profiling, build and retrospective

## Risk controls
- Keep the first two weeks graybox-focused; do not block on custom art.
- Bake and validate NavMeshes early.
- Test WebGL input and memory on a real browser by Week 4.
- Keep a known-issues list and build from a clean Git checkout.
