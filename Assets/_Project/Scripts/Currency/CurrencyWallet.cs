using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Currency
{
    /// <summary>Holds the collected currency; reports changes through GameEvents.CurrencyChanged.</summary>
    public class CurrencyWallet : MonoBehaviour
    {
        public int Amount { get; private set; }

        private void OnEnable() => GameEvents.CurrencyCollected += Add;

        private void OnDisable() => GameEvents.CurrencyCollected -= Add;

        public void Add(int value)
        {
            Amount += value;
            GameEvents.RaiseCurrencyChanged(Amount);
        }

        public bool TrySpend(int cost)
        {
            if (cost > Amount) return false;
            Amount -= cost;
            GameEvents.RaiseCurrencyChanged(Amount);
            return true;
        }

#if UNITY_EDITOR
        // Editor-only helper, available from the component's context menu in Play Mode.
        [ContextMenu("Debug/Add 100 Wisps")]
        private void DebugAdd() => Add(100);
#endif
    }
}
