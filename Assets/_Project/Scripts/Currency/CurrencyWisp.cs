using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Currency
{
    /// <summary>Currency dropped by souls: bobs in place until attracted, then flies to the collector.</summary>
    public class CurrencyWisp : MonoBehaviour
    {
        private static readonly List<CurrencyWisp> active = new();

        [SerializeField, Min(1)] private int value = 1;
        [SerializeField, Min(0f)] private float bobAmplitude = 0.08f;
        [SerializeField, Min(0f)] private float bobSpeed = 3f;
        [Tooltip("Acceleration towards the collector, in units per second squared.")]
        [SerializeField, Min(0f)] private float flyAcceleration = 40f;
        [SerializeField, Min(0.01f)] private float collectDistance = 0.3f;

        private Vector3 origin;
        private float bobPhase;
        private Transform target;
        private float speed;

        /// <summary>All wisps currently lying in the arena or flying.</summary>
        public static IReadOnlyList<CurrencyWisp> Active => active;
        public bool IsAttracted => target != null;

        private void OnEnable()
        {
            active.Add(this);
            origin = transform.position;
            bobPhase = Random.value * Mathf.PI * 2f;
            target = null;
            speed = 0f;
        }

        private void OnDisable() => active.Remove(this);

        public void Attract(Transform collector) => target = collector;

        private void Update()
        {
            if (target == null)
            {
                transform.position = origin + Vector3.up * (Mathf.Sin(Time.time * bobSpeed + bobPhase) * bobAmplitude);
                return;
            }

            speed += flyAcceleration * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            if (Vector2.Distance(transform.position, target.position) > collectDistance) return;

            GameEvents.RaiseCurrencyCollected(value);
            ObjectPools.Release(this);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState() => active.Clear();
    }
}
