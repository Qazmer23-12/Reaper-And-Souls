using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

namespace ReaperAndSouls.Core
{
    /// <summary>
    /// One Unity ObjectPool per prefab. Use Spawn() instead of Instantiate and Release() instead of Destroy
    /// for frequently spawned objects (souls, projectiles, currency wisps).
    /// </summary>
    public static class ObjectPools
    {
        private const int DefaultCapacity = 16;
        private const int MaxSize = 1000;

        private static readonly Dictionary<GameObject, ObjectPool<PoolMember>> pools = new();

        public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            if (!pools.TryGetValue(prefab.gameObject, out ObjectPool<PoolMember> pool))
            {
                pool = CreatePool(prefab.gameObject);
                pools.Add(prefab.gameObject, pool);
            }

            PoolMember instance = pool.Get();
            // Position first, then activate, so OnEnable already sees the spawn position.
            instance.transform.SetPositionAndRotation(position, rotation);
            instance.gameObject.SetActive(true);
            return instance.GetComponent<T>();
        }

        /// <summary>Returns the object to its pool, or destroys it if it was not spawned from a pool.</summary>
        public static void Release(Component component)
        {
            if (component.TryGetComponent(out PoolMember member) && member.Pool != null)
                member.Pool.Release(member);
            else
                Object.Destroy(component.gameObject);
        }

        private static ObjectPool<PoolMember> CreatePool(GameObject prefab)
        {
            Transform container = new GameObject($"{prefab.name} Pool").transform;
            ObjectPool<PoolMember> pool = null;
            pool = new ObjectPool<PoolMember>(
                createFunc: () =>
                {
                    GameObject instance = Object.Instantiate(prefab, container);
                    instance.SetActive(false);
                    if (!instance.TryGetComponent(out PoolMember member)) member = instance.AddComponent<PoolMember>();
                    member.Pool = pool;
                    return member;
                },
                actionOnRelease: member => member.gameObject.SetActive(false),
                actionOnDestroy: member =>
                {
                    if (member != null) Object.Destroy(member.gameObject);
                },
                defaultCapacity: DefaultCapacity,
                maxSize: MaxSize);
            return pool;
        }

        // Pooled instances belong to the scene, so pools are dropped when it unloads.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            pools.Clear();
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private static void OnSceneUnloaded(Scene scene) => pools.Clear();
    }
}
