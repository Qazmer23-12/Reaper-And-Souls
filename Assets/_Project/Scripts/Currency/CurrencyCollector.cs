using ReaperAndSouls.Core;
using ReaperAndSouls.Player;
using UnityEngine;

namespace ReaperAndSouls.Currency
{
    /// <summary>On the player: attracts wisps inside the pickup radius stat.</summary>
    [RequireComponent(typeof(PlayerStats))]
    public class CurrencyCollector : MonoBehaviour
    {
        private PlayerStats stats;

        private void Awake() => stats = GetComponent<PlayerStats>();

        private void OnEnable() => GameEvents.WaveEnded += OnWaveEnded;

        private void OnDisable() => GameEvents.WaveEnded -= OnWaveEnded;

        private void OnWaveEnded(int wave) => AttractAll();

        private void Update()
        {
            float radius = stats.Get(StatType.PickupRadius);
            float radiusSqr = radius * radius;
            Vector2 position = transform.position;
            foreach (CurrencyWisp wisp in CurrencyWisp.Active)
            {
                if (!wisp.IsAttracted && ((Vector2)wisp.transform.position - position).sqrMagnitude <= radiusSqr)
                    wisp.Attract(transform);
            }
        }

        /// <summary>Pulls every wisp in the arena to the player (end of a wave).</summary>
        public void AttractAll()
        {
            foreach (CurrencyWisp wisp in CurrencyWisp.Active) wisp.Attract(transform);
        }
    }
}
