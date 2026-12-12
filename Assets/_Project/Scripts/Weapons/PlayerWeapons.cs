using System;
using System.Collections.Generic;
using ReaperAndSouls.Core;
using ReaperAndSouls.Player;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>
    /// The player's weapon slots: adds, removes and arranges up to 6 weapons evenly on a ring around a mount
    /// at hand height, and makes each one float up and down with its own phase. Weapons attack from their slot.
    /// </summary>
    [RequireComponent(typeof(PlayerStats), typeof(Health))]
    public class PlayerWeapons : MonoBehaviour
    {
        [SerializeField] private List<WeaponData> startingWeapons = new();

        private readonly List<WeaponBase> weapons = new();
        private PlayerStats stats;
        private Health health;
        private Transform mount;

        public event Action Changed;

        public IReadOnlyList<WeaponBase> Weapons => weapons;
        public bool HasFreeSlot => weapons.Count < stats.Data.MaxWeaponSlots;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
            health = GetComponent<Health>();

            mount = new GameObject("WeaponMount").transform;
            mount.SetParent(transform, false);
            mount.localPosition = new Vector3(0f, stats.Data.WeaponMountHeight, 0f);
        }

        private void OnEnable() => health.Died += OnDied;

        private void OnDisable() => health.Died -= OnDied;

        private void Start()
        {
            foreach (WeaponData data in startingWeapons) TryAdd(data, 1);
        }

        /// <summary>True if the weapon fits into a free slot or merges with an equal one.</summary>
        // Recomputed every frame, so PlayerData ring values can be tuned live in Play Mode.
        private void Update()
        {
            PlayerData data = stats.Data;
            mount.localPosition = new Vector3(0f, data.WeaponMountHeight, 0f);

            float time = Time.time * data.WeaponBobSpeed;
            for (int i = 0; i < weapons.Count; i++)
            {
                // Each slot gets its own phase so the weapons do not float in sync.
                float phase = Mathf.PI * 2f * i / weapons.Count;
                Vector3 bob = Vector3.up * (Mathf.Sin(time + phase) * data.WeaponBobAmplitude);
                weapons[i].transform.localPosition = GetSlotPosition(i) + bob;
            }
        }

        public bool CanAdd(WeaponData data, int level) => HasFreeSlot || Find(data, level) != null && level < WeaponData.MaxLevel;

        /// <summary>
        /// Adds a weapon; an equal weapon of the same level merges with it into the next level,
        /// repeatedly (I + I = II, then II + II = III if another II exists).
        /// </summary>
        public bool TryAddOrMerge(WeaponData data, int level)
        {
            if (!CanAdd(data, level)) return false;

            WeaponBase same;
            while (level < WeaponData.MaxLevel && (same = Find(data, level)) != null)
            {
                Remove(same);
                level++;
            }
            return TryAdd(data, level);
        }

        public bool TryAdd(WeaponData data, int level)
        {
            if (data == null || data.Prefab == null || !HasFreeSlot) return false;

            WeaponBase weapon = Instantiate(data.Prefab, mount);
            weapon.Initialize(data, level, stats, mount);
            weapons.Add(weapon);
            weapon.transform.localPosition = GetSlotPosition(weapons.Count - 1);
            Changed?.Invoke();
            return true;
        }

        public void Remove(WeaponBase weapon)
        {
            if (!weapons.Remove(weapon)) return;
            Destroy(weapon.gameObject);
            Changed?.Invoke();
        }

        private WeaponBase Find(WeaponData data, int level) => weapons.Find(w => w.Data == data && w.Level == level);

        // Slots are spread evenly on the ring around the mount, starting at the right side.
        private Vector3 GetSlotPosition(int index)
        {
            PlayerData data = stats.Data;
            float angle = 360f * index / weapons.Count * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle) * data.WeaponOrbitVerticalScale, 0f) * data.WeaponOrbitRadius;
        }

        private void OnDied()
        {
            foreach (WeaponBase weapon in weapons) weapon.enabled = false;
        }
    }
}
