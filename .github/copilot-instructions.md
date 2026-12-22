# PRIMAL – WILD HUNT — Copilot Project Instructions

## Project Overview
- **Title:** PRIMAL – WILD HUNT
- **Genre:** Cross-platform prehistoric open-world survival crafting game inspired by *Durango: Wild Lands*.
- **Stack:** Unity 6 LTS, C#, URP, New Input System, Cinemachine, NavMesh, ScriptableObjects, Object Pooling, Addressables, Netcode for GameObjects.
- **Camera:** Fully 3D world with an oblique top-down camera (45°–60° angle), smooth follow, rotation, and pinch/scroll zoom.
- **Platforms:** Windows PC first, with mobile-ready controls, UI scaling, and rendering presets (Android/iOS) from day one.
- **Multiplayer:** Day-1 authoritative architecture supporting both client-hosted co-op and a headless Linux/Windows Dedicated Server.

## 3-Layer Modular Architecture
- **Core Engine:** Stable, decoupled mechanics (`Shared/`, `Client/`, `Server/`) communicating via interfaces, events, and data contracts.
- **Data & Content:** ScriptableObjects, Content Packs (`ContentPacks/`), and validated JSON server configs (`ServerConfigs/`).
- **Extensions:** Add-on capabilities (taming, mounts, clan emblem canvas, advanced building) added via interfaces—never by rewriting core systems.

## Mandatory Rules
- Read `AI_AGENT_GUIDE.md` before modifying code or adding systems.
- Never overwrite unrelated files or delete existing content without explicit approval.
- Add new creatures, items, weapons, armor, biomes, maps, recipes, and buildings via **ScriptableObjects**, **Content Packs**, and the **Content Registry**—not hardcoded switch statements.
- Always use stable unique string IDs (never filenames or array indices) so save files remain backward-compatible.
- Provide complete, compilable C# scripts (no pseudocode for core mechanics), including exact file paths, Inspector/prefab setup, and test steps.
- Update documentation and `CHANGELOG.md` when completing a feature, and summarize every file changed and why.
