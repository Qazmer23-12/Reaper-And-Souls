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
| [x] | UI_Icons | 7 x 16x16 | - | Center | PNG strip `UI_Icons.png`, hand-sliced: UI_Heart, UI_Wisp (HUD, shop via Game.uss), UI_LongScythe, UI_ThrowingScythe, UI_Fireball, UI_Chain, UI_Lamp (WeaponData Icon) |
| [x] | GameIcon | 32x32 (PNG 256x256, x8) | - | - | Application icon, set by Tools → Apply Release Settings |

All sprites are done (art pass finished before stage 8). Released in version 1.0.

itch.io cover: source `Docs/itch/Cover.aseprite` (126x100), exported as `Docs/itch/Cover.png` (630x500, x5). It lives outside `Assets`, so Unity does not import it.

## PNG strips (when the Aseprite Importer is not used)

The Aseprite Importer turned out unreliable here (Sprite Sheet mode made no sprites,
Animated Sprite mode trimmed frames and kept stale frame data). So the arena, boss and
UI icons go into the game as PNG strips exported from the `.aseprite` source, sliced by
hand in the `.png.meta` (fixed rects, explicit internalIDs). The `.aseprite` file is only
the source (texture-only import). **After editing a source, export its PNG strip again**
with the same layout, so the slicing and references stay valid.
The boss animation clips and controller (`Art/PossessedReaper/`) reference those sprites.

## Арена

Через Aseprite MCP, сітка 16x16, PPU 16:

- [x] Плити підлоги ×7: джерело ArenaTiles.aseprite (шар = плита), у гру йде ArenaFloor.png 112x16 (нарізка Floor_1…7; після правок у .aseprite перезібрати смужку); FloorTile.asset — WeightedRandomTile
- [x] Край/обрив ×8: джерело ArenaEdges.aseprite (шар = тайл), у гру йде ArenaEdges.png 128x16 (Edge_Top/Bottom/Left/Right, Corner_TL/TR/BL/BR); тайли в Data/Arena/Edges, ставить Build Arena Floor
- [x] Декор ×12: джерело ArenaDecor.aseprite (шар = елемент), у гру йде ArenaDecor.png 144x48:
      Crack_Glow_1/2, Bone_1/2, Moss_1/2, Candle_1..3 (кадри), Tomb_1/2 (16x24), Tree (32x32).
      Розставляє Tools → Build Arena Decor за Data/Arena/ArenaDecorData.asset
- [x] Текстура туману 64x64, безшовна: джерело ArenaFog.aseprite, у гру йде ArenaFog.png (Repeat);
      шейдер ArenaFog.shader, налаштування Data/Arena/FogData.asset, компонент ArenaFog

Палітра арени темна (фон #2B2B35 і темніше), щоб душі й зброя виділялися.
