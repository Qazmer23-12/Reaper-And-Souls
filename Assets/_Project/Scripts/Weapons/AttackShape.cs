using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>Placeholder attack visual: draws an arc, circle or line with a LineRenderer.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class AttackShape : MonoBehaviour
    {
        private const int Segments = 32;

        [Tooltip("How long a shape stays visible, in seconds.")]
        [SerializeField, Min(0f)] private float visibleTime = 0.12f;
        [Tooltip("Keep the shape visible until it is redrawn (auras).")]
        [SerializeField] private bool persistent;

        private readonly Vector3[] points = new Vector3[Segments + 3];
        private LineRenderer line;
        private float hideTimer;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.enabled = false;
        }

        private void Update()
        {
            if (persistent || hideTimer <= 0f) return;
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0f) line.enabled = false;
        }

        /// <summary>Pie-slice outline centered on direction. duration &lt;= 0 uses visibleTime.</summary>
        public void DrawArc(Vector2 center, float radius, Vector2 direction, float angle, float duration = 0f)
        {
            float start = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - angle * 0.5f;
            points[0] = center;
            for (int i = 0; i <= Segments; i++)
                points[i + 1] = center + PointOnCircle(start + angle * i / Segments, radius);
            points[Segments + 2] = center;
            Show(Segments + 3, false, duration);
        }

        public void DrawCircle(Vector2 center, float radius, float duration = 0f)
        {
            for (int i = 0; i < Segments; i++)
                points[i] = center + PointOnCircle(360f * i / Segments, radius);
            Show(Segments, true, duration);
        }

        public void DrawLine(Vector2 from, Vector2 to, float duration = 0f)
        {
            points[0] = from;
            points[1] = to;
            Show(2, false, duration);
        }

        private static Vector2 PointOnCircle(float degrees, float radius)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
        }

        private void Show(int count, bool loop, float duration)
        {
            line.positionCount = count;
            for (int i = 0; i < count; i++) line.SetPosition(i, points[i]);
            line.loop = loop;
            line.enabled = true;
            hideTimer = duration > 0f ? duration : visibleTime;
        }
    }
}
