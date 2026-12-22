---
description: "Scaffold and implement Milestone 1 (Vertical Slice) for PRIMAL - WILD HUNT"
---
Implement **Milestone 1 – Playable Vertical Slice** for **PRIMAL – WILD HUNT** following `.github/copilot-instructions.md` and `AI_AGENT_GUIDE.md`.

### Required Vertical Slice Scope
1. **World:** One small prehistoric 3D biome chunk with a basic day/night cycle and weather state.
2. **Player & Camera:** Top-down 3D player movement with a 45°–60° oblique camera (follow, rotate, zoom) supporting both PC (WASD/mouse) and Mobile (virtual joystick/touch) inputs.
3. **Ecosystem:** Three dinosaur species with state-machine AI (at least 1 passive/tameable herbivore and 1 aggressive carnivore).
4. **Core Loop:** Tree & stone gathering → inventory → crafting → campfire → basic shelter placement.
5. **Survival & Combat:** Active hunger, thirst, stamina, and melee combat with server-side validation.
6. **Content Registry PoC:** Register at least 1 creature pack and 1 item pack using stable string IDs.
7. **Dedicated Server Config:** Boot host/headless server using `ConfigLoader` reading `server.json`, `rates.json`, and `world.json` with validation and defaults.
8. **Persistence:** Save and load player/world state so progress survives a restart.

### Output Requirements
- Deliver in logical steps: **Implement → Compile → Test → Debug → Document**.
- List exact file paths, assembly definitions (`Shared`, `Client`, `Server`), Inspector/prefab setup, and Input System bindings.
- Do not leave critical mechanics as pseudocode.
