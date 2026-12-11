using System;
using System.Collections.Generic;
using ReaperAndSouls.Core;
using ReaperAndSouls.Player;
using UnityEngine;

namespace ReaperAndSouls.Weapons
{
    /// <summary>The player's weapon slots: adds, removes and arranges weapons around the player.</summary>
    [RequireComponent(typeof(PlayerStats), typeof(Health))]
    public class PlayerWeapons : MonoBehaviour
    {
        [SerializeField] private List<WeaponData> startingWeapons = new();

        private readonly List<WeaponBase> weapons = new();
        private PlayerStats stats;
        private Health health;

        public event Action Changed;

        public IReadOnlyList<WeaponBase> Weapons => weapons;
        public bool HasFreeSlot => weapons.Count < stats.Data.MaxWeaponSlots;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
            health = GetComponent<Health>();
        }

        private void OnEnable() => health.Died += OnDied;

        private void OnDisable() => health.Died -= OnDied;

        private void Start()
        {
            foreach (WeaponData data in startingWeapons) TryAdd(data, 1);
        }

        /// <summary>True if the weapon fits into a free slot or merges with an equal one.</summary>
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

            WeaponBase weapon = Instantiate(data.Prefab, transform);
            weapon.Initialize(data, level, stats);
            weapons.Add(weapon);
            ArrangeSlots();
            Changed?.Invoke();
            return true;
        }

        public void Remove(WeaponBase weapon)
        {
            if (!weapons.Remove(weapon)) return;
            Destroy(weapon.gameObject);
            ArrangeSlots();
            Changed?.Invoke();
        }

        private WeaponBase Find(WeaponData data, int level) => weapons.Find(w => w.Data == data && w.Level == level);

        // Spreads weapons evenly on a circle around the player, starting at the top.
        private void ArrangeSlots()
        {
            float radius = stats.Data.WeaponOrbitRadius;
            for (int i = 0; i < weapons.Count; i++)
            {
                float angle = (90f + 360f * i / weapons.Count) * Mathf.Deg2Rad;
                weapons[i].transform.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }
        }

        private void OnDied()
        {
            foreach (WeaponBase weapon in weapons) weapon.enabled = false;
        }
    }
}
