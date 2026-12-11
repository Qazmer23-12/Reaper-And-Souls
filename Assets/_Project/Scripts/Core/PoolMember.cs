using UnityEngine;
using UnityEngine.Pool;

namespace ReaperAndSouls.Core
{
    /// <summary>Added automatically to pooled instances; remembers which pool they return to.</summary>
    [DisallowMultipleComponent]
    public class PoolMember : MonoBehaviour
    {
        public IObjectPool<PoolMember> Pool { get; set; }
    }
}
