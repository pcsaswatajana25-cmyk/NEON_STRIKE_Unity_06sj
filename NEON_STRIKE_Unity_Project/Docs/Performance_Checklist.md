# Performance and QA Checklist

## Measurement
Profile a Development Build on the target mid-range laptop. Record CPU frame time, GPU frame time, memory, draw calls, batches, GC allocations, and frame-time spikes. A 60 FPS target corresponds to approximately 16.67 ms per frame.

## Top three likely areas to investigate
1. **Rendering / overdraw:** use URP, baked lighting where practical, occlusion culling, LODs, GPU instancing, and reduce transparent full-screen effects.
2. **Physics / AI update cost:** use simple colliders, limit active agents, stagger path recalculation, and avoid unnecessary per-frame allocations.
3. **GC / object creation:** pool repeated projectiles, hit effects, and pickups; avoid LINQ/string allocations in Update; cache component references.

These are investigation priorities, not claims that profiling has already proven them to be the top bottlenecks.

## 15-minute regression
- Launch, start, pause, resume, change settings.
- Play each level; collect cores; activate checkpoints.
- Take damage, die, respawn, complete levels.
- Confirm save survives application restart.
- Confirm no stuck enemy, missing exit, broken scene transition, or input lock.
- Run Windows and WebGL smoke tests.
