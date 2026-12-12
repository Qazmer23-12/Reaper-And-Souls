# Reaper & Souls

2D arena survival game in the style of Brotato. A young novice Reaper catches souls that escaped the afterlife.
Full design document: `Docs/TZ.md` (in Russian). Read it before starting any new stage.

## Communication
- Reply to the user in Ukrainian (they may also write in Russian).
- Work stage by stage following the WBS in `Docs/TZ.md`. After each stage, tell the user what to check in the Unity Editor.
- The user tests everything in the Unity Editor themselves. Describe any scene, prefab or Inspector setup as clear manual steps.

## Tech stack
- Unity 6 (6000.6.7f1), Universal 2D template (URP 2D Renderer), C#.
- Input System package (`Assets/Settings/InputSystem_Actions.inputactions`).
- Art: Aseprite. `.aseprite` files are imported directly with the Aseprite Importer; animation tags = animation clips.
- Pixel art: 16x16 grid, Pixels Per Unit = 16, Filter Mode = Point, Compression = None.
- UI text and in-game strings: English only (no localization system).
- Targets: Windows and WebGL (itch.io).

## Code principles (mandatory)
- **DRY:** no duplicated logic. Shared behaviour lives in base classes or reusable components.
- **KISS:** simplest solution that works. No DI frameworks, no ECS, inheritance at most one level deep.
- **SOLID:** one responsibility per class; extend via new classes/assets, not by editing existing ones; depend on interfaces (e.g. `IDamageable`).
- All tunable numbers live in ScriptableObjects (`PlayerData`, `WeaponData`, `EnemyData`, `WaveData`, `ShopItemData`), never hard-coded.
- Systems talk through events (`GameEvents`) and interfaces, not direct references between managers.
- Pool frequently spawned objects (souls, projectiles, currency wisps) with `ObjectPool<T>`.
- Code comments in English. Use `[SerializeField] private` fields instead of public fields.
- Remove `Debug.Log` calls before a stage is considered finished.

## Folder structure
```
Assets/
  _Project/
    Art/          (.aseprite files, sprites)
    Audio/
    Data/         (ScriptableObject assets: Player, Weapons, Enemies, Boss, Waves, ShopItems)
    Prefabs/
    Scenes/       (MainMenu, Game)
    UI/           (UI Toolkit: UXML screens, Game.uss, PanelSettings)
    Scripts/
      Core/       (GameEvents, ObjectPools, Health, StatusEffects, Layers, interfaces)
      Arena/      (ArenaBounds, CameraFollow)
      Audio/      (AudioManager, AudioData, VolumeSettings)
      Player/
      Weapons/
      Enemies/
      Boss/       (BossController, BossData, boss-only attacks)
      Waves/
      Shop/
      Currency/   (CurrencyWisp, CurrencyCollector, CurrencyWallet)
      UI/
      DevTools/   (test helpers such as TrainingDummy; not used by the game)
```

## Key design facts
- Auto-attack: the player only moves; every weapon finds the nearest target in range and attacks on its own cooldown. Up to 6 weapon slots.
- Weapons: long scythe (melee arc), throwing scythe (boomerang, pierces), purple fireball (homing, AoE), chain (line + short stun), lamp (damage/slow aura).
- Souls (one base prefab, tinted via `SpriteRenderer.color` from `EnemyData`; sprites are drawn in white/grey):
  wandering = bright green, fugitive = red, malicious spirit = dark blue, possessed = dark grey, ghost = lilac + semi-transparent.
- Currency: bright white wisps with a light green glow, dropped by souls.
- Boss: Possessed Reaper on wave 20, three phases.
- Crit chance (base 5%, x2 damage), heal 30% after each wave, healing potion always in the shop.

## Git
- Commit after each working stage with a short English message.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/` (already in `.gitignore`).
