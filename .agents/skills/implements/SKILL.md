---
name: implements
description: Use before every implementation request in this repository, including new features, changes to existing behavior, bug fixes, and refactors. Apply the Unity script placement rules whenever creating or organizing scripts.
---

# Script placement

Choose the folder by asking whether another project could use the code without this game's rules, assets, or types.

- Put reusable patterns, systems, and shared features in `Assets/Zelda'sBook/Script/<SystemName>/`. Keep each system and its supporting scripts together. Shared code must work without references to `Assets/Script/`.
- Put game-specific features, rules, and integrations in `Assets/Script/<FeatureName>/`. Game code can depend on shared systems.

For a feature with both parts, keep the generic mechanism in Zelda's Book and the game-specific behavior in the game folder. For example, put a generic object pool in `Assets/Zelda'sBook/Script/Pool/ObjectPool.cs` and the enemy spawner that uses it in `Assets/Script/Enemy/EnemySpawner.cs`.

Reuse an existing matching folder when available. Apply these rules to new scripts and requested reorganizations. Leave unrelated files in place and preserve Unity `.meta` files and GUIDs when moving assets.
