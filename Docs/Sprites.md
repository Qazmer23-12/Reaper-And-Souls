# Sprites

Aseprite files in `Assets/_Project/Art` (`.ase`). Import: PPU 16, Filter Point, Compression None, Mesh Type Full Rect.

| Done | Sprite | Size | Tags | Pivot | Used by |
| --- | --- | --- | --- | --- | --- |
| [x] | Reaper | 32x32 | Idle, Run | Bottom Center | Player (PlayerAnimation, flips by direction) |
| [x] | Soul | 16x16 | Fly, Death | Center | Soul base prefab (tinted from EnemyData) |
| [x] | Wisp | 8x8 | Idle | Center | CurrencyWisp |
| [x] | LongScythe | 32x32 | - | Bottom Center | Long Scythe weapon |
| [x] | ThrowScythe | 16x16 | - | Center | Throwing Scythe weapon and ScytheProjectile |
| [x] | Fireball | 16x16 | Burn | Center | FireballProjectile (faces flight direction) |
| [x] | Lamp | 16x16 | Idle | Center | Lamp weapon |
| [x] | ChainLink | 8x8 | - | Center | Chain weapon and its tiled strike line |
| [x] | SoulBolt | 8x8 | Idle | Center | SoulProjectile (Malicious Spirit, boss fan) |
| [x] | Possessed | 24x24 | Fly, Death | Center | Possessed variant |
| [x] | PossessedReaper | 64x64 | Idle, Swing, Dash | Bottom Center | Boss: PNG strip `PossessedReaper.png` (12 full 64x64 frames, hand-sliced), clips and controller in `Art/PossessedReaper/`; collider offset to the body |

## Залишилось

- [ ] **UI_Icons.aseprite**: по 16x16, Import Mode Individual Sprites, Pivot Center.
      Серце, огонек, іконки 5 видів зброї (LongScythe, ThrowingScythe, Fireball,
      Chain, Lamp) для карток магазину й поля Icon у WeaponData.

### Арена

Через Aseprite MCP, сітка 16x16, PPU 16, Individual Sprites:

- [x] Плити підлоги ×7: джерело ArenaTiles.aseprite (шар = плита), у гру йде ArenaFloor.png 112x16 (нарізка Floor_1…7; після правок у .aseprite перезібрати смужку); FloorTile.asset — WeightedRandomTile
- [x] Край/обрив ×8: джерело ArenaEdges.aseprite (шар = тайл), у гру йде ArenaEdges.png 128x16 (Edge_Top/Bottom/Left/Right, Corner_TL/TR/BL/BR); тайли в Data/Arena/Edges, ставить Build Arena Floor
- [x] Декор ×12: джерело ArenaDecor.aseprite (шар = елемент), у гру йде ArenaDecor.png 144x48:
      Crack_Glow_1/2, Bone_1/2, Moss_1/2, Candle_1..3 (кадри), Tomb_1/2 (16x24), Tree (32x32).
      Розставляє Tools → Build Arena Decor за Data/Arena/ArenaDecorData.asset
- [x] Текстура туману 64x64, безшовна: джерело ArenaFog.aseprite, у гру йде ArenaFog.png (Repeat);
      шейдер ArenaFog.shader, налаштування Data/Arena/FogData.asset, компонент ArenaFog

Палітра арени темна (фон #2B2B35 і темніше), щоб душі й зброя виділялися.
