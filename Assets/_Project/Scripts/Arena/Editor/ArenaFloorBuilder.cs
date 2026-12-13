using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace ReaperAndSouls.Arena.EditorTools
{
    /// <summary>
    /// Editor setup: creates the floor WeightedRandomTile (once) and rebuilds the floor Tilemap
    /// so it covers the ArenaBounds area. Safe to run again: the existing "Floor" object is replaced
    /// and the existing tile asset (with any weights edited by hand) is reused.
    /// </summary>
    public static class ArenaFloorBuilder
    {
        // PNG strip exported from ArenaTiles.aseprite, sliced 16x16 into Floor_1..Floor_7.
        private const string SpritesPath = "Assets/_Project/Art/Arena/ArenaFloor.png";
        private const string TileFolder = "Assets/_Project/Data/Arena";
        private const string TilePath = TileFolder + "/FloorTile.asset";
        private const string FloorName = "Floor";
        private const int DefaultSortingOrder = -10;

        // Initial weights only; afterwards edit them on the FloorTile asset.
        // Floor_1..4 are damaged (Floor_3 = two halves), Floor_5..7 are clean.
        // 3 clean x70 = 70%, halves 15 = 5%, 3 other damaged x25 = 25% (total 300).
        private const string HalvesSprite = "Floor_3";
        private static readonly string[] CleanSprites = { "Floor_5", "Floor_6", "Floor_7" };
        private const int CleanWeight = 70;
        private const int HalvesWeight = 15;
        private const int DamagedWeight = 25;

        [MenuItem("Tools/Reaper & Souls/Build Arena Floor")]
        private static void Build()
        {
            var arena = Object.FindAnyObjectByType<ArenaBounds>();
            if (arena == null)
            {
                EditorUtility.DisplayDialog("Build Arena Floor", "Open the Game scene: no ArenaBounds found.", "OK");
                return;
            }

            WeightedRandomTile tile = LoadOrCreateTile();
            if (tile == null) return;

            // Keep the look of the old floor (material, sorting) and remove it.
            Material material = null;
            int sortingOrder = DefaultSortingOrder;
            Transform old = arena.transform.Find(FloorName);
            if (old != null)
            {
                Renderer oldRenderer = old.GetComponentInChildren<Renderer>();
                if (oldRenderer != null)
                {
                    material = oldRenderer.sharedMaterial;
                    sortingOrder = oldRenderer.sortingOrder;
                }
                Undo.DestroyObjectImmediate(old.gameObject);
            }

            var grid = new GameObject(FloorName, typeof(Grid));
            Undo.RegisterCreatedObjectUndo(grid, "Build Arena Floor");
            grid.transform.SetParent(arena.transform, false);

            var tilesObject = new GameObject("Tiles", typeof(Tilemap), typeof(TilemapRenderer));
            tilesObject.transform.SetParent(grid.transform, false);

            var tilemapRenderer = tilesObject.GetComponent<TilemapRenderer>();
            tilemapRenderer.sortingOrder = sortingOrder;
            if (material != null) tilemapRenderer.sharedMaterial = material;

            Fill(tilesObject.GetComponent<Tilemap>(), tile, arena.Area.size);

            EditorSceneManager.MarkSceneDirty(arena.gameObject.scene);
            Selection.activeGameObject = tilesObject;
        }

        private static void Fill(Tilemap tilemap, TileBase tile, Vector2 size)
        {
            // The grid sits at the arena center, so cells span -size/2 .. size/2.
            var origin = new Vector3Int(Mathf.FloorToInt(-size.x * 0.5f), Mathf.FloorToInt(-size.y * 0.5f), 0);
            var cells = new Vector3Int(Mathf.CeilToInt(size.x), Mathf.CeilToInt(size.y), 1);
            TileBase[] tiles = Enumerable.Repeat(tile, cells.x * cells.y).ToArray();
            tilemap.SetTilesBlock(new BoundsInt(origin, cells), tiles);
        }

        private static WeightedRandomTile LoadOrCreateTile()
        {
            var existing = AssetDatabase.LoadAssetAtPath<WeightedRandomTile>(TilePath);
            if (existing != null) return existing;

            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(SpritesPath)
                .OfType<Sprite>()
                .OrderBy(s => s.name)
                .ToArray();
            if (sprites.Length == 0)
            {
                EditorUtility.DisplayDialog("Build Arena Floor", $"No sprites found in {SpritesPath}.", "OK");
                return null;
            }

            if (!AssetDatabase.IsValidFolder(TileFolder))
                AssetDatabase.CreateFolder("Assets/_Project/Data", "Arena");

            var tile = ScriptableObject.CreateInstance<WeightedRandomTile>();
            AssetDatabase.CreateAsset(tile, TilePath);

            var serialized = new SerializedObject(tile);
            SerializedProperty entries = serialized.FindProperty("entries");
            entries.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("sprite").objectReferenceValue = sprites[i];
                entry.FindPropertyRelative("weight").intValue = DefaultWeight(sprites[i].name);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return tile;
        }

        private static int DefaultWeight(string spriteName)
        {
            if (CleanSprites.Contains(spriteName)) return CleanWeight;
            if (spriteName == HalvesSprite) return HalvesWeight;
            return DamagedWeight;
        }
    }
}
