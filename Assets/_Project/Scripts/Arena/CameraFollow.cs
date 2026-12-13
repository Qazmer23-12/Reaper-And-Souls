using UnityEngine;

namespace ReaperAndSouls.Arena
{
    /// <summary>Smoothly follows a target and keeps the view inside the arena.</summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private ArenaBounds arena;
        [SerializeField, Min(0f)] private float smoothTime = 0.15f;
        [Tooltip("How far (units) the view may go past the arena border, so the arena edge stays visible.")]
        [SerializeField, Min(0f)] private float edgeMargin = 1.5f;

        private Camera cam;
        private Vector3 velocity;

        private void Awake() => cam = GetComponent<Camera>();

        private void LateUpdate()
        {
            if (target == null) return;

            Vector2 desired = target.position;
            if (arena != null)
            {
                var halfView = new Vector2(cam.orthographicSize * cam.aspect, cam.orthographicSize);
                halfView = Vector2.Max(Vector2.zero, halfView - Vector2.one * edgeMargin);
                desired = arena.ClampView(desired, halfView);
            }

            var goal = new Vector3(desired.x, desired.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
        }
    }
}
