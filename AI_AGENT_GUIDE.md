# AI_AGENT_GUIDE.md — PRIMAL – WILD HUNT

## 1. Project Overview
- **Game:** PRIMAL – WILD HUNT (prehistoric top-down 3D survival crafting game, inspired by *Durango: Wild Lands*).
- **Engine & Packages:** Unity 6 LTS, C#, URP, New Input System, Cinemachine, NavMesh, ScriptableObjects, Object Pooling, Addressables, Netcode for GameObjects.
- **Target Platforms:** Windows PC (60+ FPS) and Android/iOS (30 FPS min / 60 FPS target).

## 2. Repository Structure & Assembly Boundaries
```text
PrimalWildHunt/
├── UnityProject/Assets/_Project/
│   ├── Art/ (Animations, Audio, Materials, Models, Prefabs)
│   ├── Scenes/
│   ├── Scripts/
│   │   ├── Shared/   # Pure simulation, DTOs, Config, Registry (NO UI/URP/Audio)
│   │   ├── Client/   # Camera, Input, UI, Rendering, Audio, VFX
│   │   ├── Server/   # Headless loop, Persistence, Anti-Cheat, Console Commands
│   │   └── Editor/   # PRIMAL GAME CONTENT MANAGER & validators
│   ├── ScriptableObjects/
│   └── ServerConfigs/ (server.json, rates.json, world.json, whitelist.json)
├── ContentPacks/BaseGame/
├── Documentation/
├── .github/workflows/
├── AGENTS.md
├── AI_AGENT_GUIDE.md
├── ARCHITECTURE.md
└── CHANGELOG.md
```

## 3. Non-Destructive Modification Rules
1. Read `README.md`, `AI_AGENT_GUIDE.md`, `ARCHITECTURE.md`, and relevant module docs before coding.
2. Inspect existing implementations and dependencies before writing new code; never duplicate features.
3. Modify only the modules required by your assigned task. Preserve public interfaces unless an approved migration is requested.
4. Never overwrite unrelated files or delete existing content without explicit approval.
5. Add new creatures, items, weapons, armor, biomes, maps, recipes, and buildings via **ScriptableObjects**, **Content Packs**, and the **Content Registry** using stable unique IDs.
6. Separate balance values from gameplay code using ScriptableObjects and validated JSON configs (`server.json`, `rates.json`, `world.json`).

## 4. Branching, Validation & Pull Request Rules
- `main` — Stable, validated builds only.
- `develop` — Integrated active development branch.
- `feature/<scope>` — Individual tasks (e.g., `feature/milestone-1-config`, `feature/new-dinosaur`).
- Never commit secrets, API keys, or server passwords.
- Before finishing any task:
  - Verify C# compilation and Content Registry integrity (no duplicate IDs or missing references).
  - Run or update relevant EditMode/PlayMode tests.
  - Update documentation and `CHANGELOG.md`.
  - Provide a list of every modified/created file and why it changed.
