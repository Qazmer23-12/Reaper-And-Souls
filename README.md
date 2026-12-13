# Reaper & Souls

![Reaper & Souls cover](Docs/itch/Cover.png)

**The afterlife has a leak.** You are a novice Reaper on your first shift, and the souls have escaped. Survive 20 waves on a dark arena between worlds, spend the wisps the souls drop on new weapons and charms, and face the Possessed Reaper: a veteran who hoarded souls instead of letting them go.

A survivors-like arena game in the spirit of Brotato: you only move, and every weapon attacks on its own.

**▶ Play it on itch.io (browser or Windows): https://qazmer.itch.io/reaper-and-souls**

**⬇ Download for Windows:** [GitHub Release v1.0](https://github.com/Qazmer23-12/Reaper-And-Souls/releases/tag/v1.0) (extract the zip and run `ReaperAndSouls.exe`)

| Wave 13 | Boss: the Possessed Reaper |
| --- | --- |
| ![Wave 13: the Reaper surrounded by souls](Docs/itch/Screenshot_3.png) | ![Wave 20: boss fight with the Possessed Reaper](Docs/itch/Screenshot_1.png) |

![The shop between waves: weapons, items, lock and reroll](Docs/itch/Screenshot_2.png)

## Features

- **5 weapons:** long scythe sweep, boomerang throwing scythe, homing purple fireball, stunning chain, and a lamp aura that burns and slows.
- **5 kinds of souls:** green wanderers that swarm, red fugitives that run, blue malicious spirits that shoot, grey possessed that split apart, and lilac ghosts that turn intangible.
- **Up to 6 weapon slots.** Two copies of a weapon at the same level merge into a stronger one (levels I–IV).
- **A shop between waves:** weapons, stat items and healing potions. You can lock offers and reroll the rest.
- **A three-phase boss fight** with sweeps, dashes, soul volleys and copies of the boss.
- Pixel art with glowing 2D lighting.

## Controls

| Action | Input |
| --- | --- |
| Move | WASD / Arrow keys |
| Pause | Esc / P |
| Menus | Mouse |

## Tech stack

- **Unity 6** (6000.6.7f1), **Universal Render Pipeline 2D** (2D lights, Bloom)
- **C#**, Input System, UI Toolkit
- **Aseprite** for pixel art (16x16 grid, PPU 16)
- Targets: Windows and WebGL

## Architecture

- **Data in ScriptableObjects.** Every tunable number lives in an asset: `PlayerData`, `WeaponData`, `EnemyData`, `WaveData`, `BossData`, `ShopItemData`, `ShopData`. New content and balance changes need no code.
- **Small behaviour components.** One base `Soul` prefab gets its type from `EnemyData` and its behaviour from single-purpose components: `ChaseMovement`, `FleeMovement`, `KeepDistanceMovement`, `ContactDamage`, `RangedShooter`, `SplitOnDeath`, `PhaseInvulnerability`. The boss reuses the same parts and turns them on by phase. Weapons inherit from one `WeaponBase` and override only `Attack()`.
- **`GameEvents`.** Systems talk through static events (soul caught, currency changed, wave started or ended, boss phase changed), so the UI, audio, waves and shop do not reference each other directly. Damage goes through the `IDamageable` interface.
- **`ObjectPools`.** Souls, projectiles and currency wisps are pooled with Unity's `ObjectPool<T>` instead of being instantiated and destroyed.

```
Assets/_Project/
  Art/  Audio/  Data/  Prefabs/  Scenes/  UI/
  Scripts/  Core/ Arena/ Audio/ Player/ Weapons/ Enemies/ Boss/ Waves/ Shop/ Currency/ UI/ Editor/ DevTools/
```

## Opening the project

1. Install Unity **6000.6.7f1** with the Windows and WebGL build modules.
2. Open this folder in Unity Hub and start from `Assets/_Project/Scenes/MainMenu.unity`.
3. Builds: **Tools → Reaper & Souls → Build Windows / Build WebGL**. The output goes to `Builds/`.

## AI disclosure

Designed and directed by Qazmer; some art and audio created with AI tools. Music and sound effects are procedurally synthesized.

---

© 2026 Qazmer. All rights reserved.
