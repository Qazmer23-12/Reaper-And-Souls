using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace ReaperAndSouls.Arena.EditorTools
{
    /// <summary>
    /// Editor setup: creates the arena tile assets (once) and rebuilds the arena tilemaps:
    /// the floor covers the ArenaBounds area, the edge ring sits just outside it.
    /// Safe to run again: the existing "Floor" object is replaced and existing tile assets
    /// (with any weights edited by hand) are reused. The arena collider is not touched.
    /// </summary>
    public static class ArenaFloorBuilder
    {
        // PNG strips exported from ArenaTiles.aseprite / ArenaEdges.aseprite, sliced 16x16.
        private const string FloorSpritesPath = "Assets/_Project/Art/Arena/ArenaFloor.png";
        private const string EdgeSpritesPath = "Assets/_Project/Art/Arena/ArenaEdges.png";
        private const string DataFolder = "Assets/_Project/Data/Arena";
        private const string EdgeFolder = DataFolder + "/Edges";
        private const string FloorTilePath = DataFolder + "/FloorTile.asset";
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

        private const string Top = "Edge_Top", Bottom = "Edge_Bottom", Left = "Edge_Left", Right = "Edge_Right";
        private const string CornerTL = "Corner_TL", CornerTR = "Corner_TR", CornerBL = "Corner_BL", CornerBR = "Corner_BR";
        private static readonly string[] EdgeSprites = { Top, Bottom, Left, Right, CornerTL, CornerTR, CornerBL, CornerBR };

        [MenuItem("Tools/Reaper & Souls/Build Arena Floor")]
        private static void Build()
        {
            var arena = Object.FindAnyObjectByType<ArenaBounds>();
            if (arena == null)
            {
                ShowError("Open the Game scene: no ArenaBounds found.");
                return;
            }

            WeightedRandomTile floorTile = LoadOrCreateFloorTile();
            Dictionary<string, TileBase> edgeTiles = LoadOrCreateEdgeTiles();
            if (floorTile == null || edgeTiles == null) return;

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

            BoundsInt area = ArenaCells(arena.Area.size);
            Tilemap floor = CreateTilemap(grid.transform, "Tiles", material, sortingOrder);
            FillFloor(floor, floorTile, area);
            Tilemap edges = CreateTilemap(grid.transform, "Edges", material, sortingOrder);
            FillEdges(edges, edgeTiles, area);

            EditorSceneManager.MarkSceneDirty(arena.gameObject.scene);
            Selection.activeGameObject = grid;
        }

        // The grid sits at the arena center, so cells span -size/2 .. size/2.
        private static BoundsInt ArenaCells(Vector2 size)
        {
            var origin = new Vector3Int(Mathf.FloorToInt(-size.x * 0.5f), Mathf.FloorToInt(-size.y * 0.5f), 0);
            var cells = new Vector3Int(Mathf.CeilToInt(size.x), Mathf.CeilToInt(size.y), 1);
            return new BoundsInt(origin, cells);
        }

        private static Tilemap CreateTilemap(Transform grid, string name, Material material, int sortingOrder)
        {
            var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            go.transform.SetParent(grid, false);

            var tilemapRenderer = go.GetComponent<TilemapRenderer>();
            tilemapRenderer.sortingOrder = sortingOrder;
            if (material != null) tilemapRenderer.sharedMaterial = material;
            return go.GetComponent<Tilemap>();
        }

        private static void FillFloor(Tilemap tilemap, TileBase tile, BoundsInt area)
        {
            TileBase[] tiles = Enumerable.Repeat(tile, area.size.x * area.size.y).ToArray();
            tilemap.SetTilesBlock(area, tiles);
        }

        // One ring of cells just outside the floor: sides along the floor, corners diagonally.
        private static void FillEdges(Tilemap tilemap, Dictionary<string, TileBase> tiles, BoundsInt area)
        {
            int left = area.xMin - 1, right = area.xMax, bottom = area.yMin - 1, top = area.yMax;

            for (int x = area.xMin; x < area.xMax; x++)
            {
                tilemap.SetTile(new Vector3Int(x, top, 0), tiles[Top]);
                tilemap.SetTile(new Vector3Int(x, bottom, 0), tiles[Bottom]);
            }
            for (int y = area.yMin; y < area.yMax; y++)
            {
                tilemap.SetTile(new Vector3Int(left, y, 0), tiles[Left]);
                tilemap.SetTile(new Vector3Int(right, y, 0), tiles[Right]);
            }
            tilemap.SetTile(new Vector3Int(left, top, 0), tiles[CornerTL]);
            tilemap.SetTile(new Vector3Int(right, top, 0), tiles[CornerTR]);
            tilemap.SetTile(new Vector3Int(left, bottom, 0), tiles[CornerBL]);
            tilemap.SetTile(new Vector3Int(right, bottom, 0), tiles[CornerBR]);
        }

        private static WeightedRandomTile LoadOrCreateFloorTile()
        {
            var existing = AssetDatabase.LoadAssetAtPath<WeightedRandomTile>(FloorTilePath);
            if (existing != null) return existing;

            Sprite[] sprites = LoadSprites(FloorSpritesPath).OrderBy(s => s.name).ToArray();
            if (sprites.Length == 0)
            {
                ShowError($"No sprites found in {FloorSpritesPath}.");
                return null;
            }

            EnsureFolder(DataFolder);
            var tile = ScriptableObject.CreateInstance<WeightedRandomTile>();
            AssetDatabase.CreateAsset(tile, FloorTilePath);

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

        private static Dictionary<string, TileBase> LoadOrCreateEdgeTiles()
        {
            Dictionary<string, Sprite> sprites = LoadSprites(EdgeSpritesPath).ToDictionary(s => s.name);
            var tiles = new Dictionary<string, TileBase>();

            foreach (string name in EdgeSprites)
            {
                string path = $"{EdgeFolder}/{name}.asset";
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (tile == null)
                {
                    if (!sprites.TryGetValue(name, out Sprite sprite))
                    {
                        ShowError($"Sprite {name} not found in {EdgeSpritesPath}.");
                        return null;
                    }
                    EnsureFolder(EdgeFolder);
                    tile = ScriptableObject.CreateInstance<Tile>();
                    tile.sprite = sprite;
                    tile.colliderType = Tile.ColliderType.None;
                    AssetDatabase.CreateAsset(tile, path);
                }
                tiles[name] = tile;
            }
            AssetDatabase.SaveAssets();
            return tiles;
        }

        private static IEnumerable<Sprite> LoadSprites(string path) =>
            AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>();

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            int slash = folder.LastIndexOf('/');
            EnsureFolder(folder[..slash]);
            AssetDatabase.CreateFolder(folder[..slash], folder[(slash + 1)..]);
        }

        private static int DefaultWeight(string spriteName)
        {
            if (CleanSprites.Contains(spriteName)) return CleanWeight;
            if (spriteName == HalvesSprite) return HalvesWeight;
            return DamagedWeight;
        }

        private static void ShowError(string message) =>
            EditorUtility.DisplayDialog("Build Arena Floor", message, "OK");
    }
}
