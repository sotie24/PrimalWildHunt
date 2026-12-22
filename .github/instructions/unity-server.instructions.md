---
applyTo: "**/Scripts/Server/**/*.cs"
---
# Unity Dedicated Server & Persistence Rules

- **Server Authority:** Never trust client-sent positions, damage numbers, inventory counts, crafting outputs, or taming states without server-side validation.
- **Anti-Cheat Sanity Checks:** Validate movement speed/teleport deltas, attack range/cooldowns, line-of-sight/distance for gathering, and resource availability before mutating state.
- **Configurable Server Files:** Load startup settings from `ServerConfigs/` (`server.json`, `rates.json`, `world.json`, `whitelist.json`, `bans.json`) with validation and safe defaults; never hardcode ports, tick rates, XP/gather multipliers, or spawn seeds.
- **Persistence:** Write atomic snapshots (write temp file → verify → replace) with an explicit `schemaVersion` field for players, inventories, tamed creatures, and placed structures.
- **Headless Loop:** Avoid frame-dependent rendering calls, `Camera.main`, or Editor-only APIs; guard any optional debug visuals with `#if !UNITY_SERVER`.
