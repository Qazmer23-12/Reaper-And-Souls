using UnityEngine;

namespace ReaperAndSouls.Arena
{
    /// <summary>
    /// Builds the drifting fog layers around the arena on start: one quad per FogData layer,
    /// covering the arena plus a margin. The ArenaFog shader does the scrolling and the arena mask.
    /// </summary>
    public class ArenaFog : MonoBehaviour
    {
        private const string QuadMesh = "Quad.fbx";

        [SerializeField] private FogData data;
        [SerializeField] private ArenaBounds arena;

        private static readonly int PixelsPerUnit = Shader.PropertyToID("_PixelsPerUnit");
        private static readonly int Drift = Shader.PropertyToID("_Drift");
        private static readonly int Offset = Shader.PropertyToID("_Offset");
        private static readonly int Scale = Shader.PropertyToID("_Scale");
        private static readonly int Opacity = Shader.PropertyToID("_Opacity");
        private static readonly int ArenaRect = Shader.PropertyToID("_ArenaRect");
        private static readonly int BandWidth = Shader.PropertyToID("_BandWidth");
        private static readonly int BandOpacity = Shader.PropertyToID("_BandOpacity");
        private static readonly int AbyssOpacity = Shader.PropertyToID("_AbyssOpacity");
        private static readonly int AbyssFade = Shader.PropertyToID("_AbyssFade");

        private Material material;

        private void Start()
        {
            if (data == null || arena == null || data.Shader == null || data.Texture == null) return;

            Rect area = arena.Area;
            // Texture on the material itself so Unity also fills _MainTex_TexelSize.
            material = new Material(data.Shader) { mainTexture = data.Texture };
            Mesh quad = Resources.GetBuiltinResource<Mesh>(QuadMesh);

            for (int i = 0; i < data.Layers.Length; i++)
                CreateLayer(i, data.Layers[i], area, quad);
        }

        private void CreateLayer(int index, FogData.Layer layer, Rect area, Mesh quad)
        {
            var go = new GameObject($"FogLayer{index + 1}");
            go.transform.SetParent(transform, false);
            go.transform.position = area.center;
            go.transform.localScale = new Vector3(
                area.width + data.CoverMargin * 2f, area.height + data.CoverMargin * 2f, 1f);

            go.AddComponent<MeshFilter>().sharedMesh = quad;
            var meshRenderer = go.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.sortingOrder = data.SortingOrder;

            var block = new MaterialPropertyBlock();
            block.SetFloat(PixelsPerUnit, data.PixelsPerUnit);
            block.SetVector(Drift, layer.Drift);
            block.SetVector(Offset, layer.Offset);
            block.SetFloat(Scale, layer.Scale);
            block.SetFloat(Opacity, layer.Opacity);
            block.SetVector(ArenaRect, new Vector4(area.center.x, area.center.y, area.width * 0.5f, area.height * 0.5f));
            block.SetFloat(BandWidth, data.BandWidth);
            block.SetFloat(BandOpacity, data.BandOpacity);
            block.SetFloat(AbyssOpacity, data.AbyssOpacity);
            block.SetFloat(AbyssFade, data.AbyssFade);
            meshRenderer.SetPropertyBlock(block);
        }

        private void OnDestroy()
        {
            if (material != null) Destroy(material);
        }
    }
}
