---
applyTo: "**/Scripts/Shared/**/*.cs"
---
# Unity Shared Simulation & Data Rules

- **Headless Safe:** Do NOT reference `UnityEngine.UI`, `TMPro`, `Cinemachine`, audio, VFX, or URP rendering namespaces inside `Shared/`.
- **Data-Driven:** Define creatures, items, recipes, biomes, and buildings as `ScriptableObject` definitions or pure C# serializable DTOs registered through the Content Registry.
- **Stable IDs:** Every entity/content definition must expose a unique, immutable string `Id` (e.g., `creature.parasaurolophus`, `item.stone_axe`).
- **Config Compatibility:** Keep JSON config models (`server.json`, `rates.json`, `world.json`) strictly typed with safe default fallbacks and range validation on load.
- **No Tight Coupling:** Systems must communicate through interfaces, C# events, or data contracts rather than direct singleton calls across unrelated modules.
