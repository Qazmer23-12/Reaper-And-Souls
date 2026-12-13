using ReaperAndSouls.Core;
using ReaperAndSouls.Currency;
using ReaperAndSouls.Player;
using ReaperAndSouls.Shop;
using ReaperAndSouls.Weapons;
using UnityEngine;

namespace ReaperAndSouls.DevTools
{
    /// <summary>
    /// Temporary IMGUI HUD and shop for testing until the real UI (stage 7):
    /// health, currency, wave timer, and every shop action.
    /// </summary>
    public class DebugGameGUI : MonoBehaviour
    {
        [SerializeField] private ShopManager shop;
        [SerializeField] private CurrencyWallet wallet;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private PlayerWeapons weapons;
        [SerializeField, Min(0.5f)] private float scale = 1.5f;

        private float health;
        private float maxHealth;
        private int wave;
        private float waveEndTime;
        private int soulsCaught;
        private string banner;
        private float bossHealth;
        private float bossMaxHealth;
        private int bossPhase;

        // Only in the editor and development builds: release builds never show it.
        private void Awake()
        {
            if (!Debug.isDebugBuild) enabled = false;
        }

        private void OnEnable()
        {
            GameEvents.PlayerHealthChanged += OnHealthChanged;
            GameEvents.WaveStarted += OnWaveStarted;
            GameEvents.SoulCaught += OnSoulCaught;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.RunWon += OnRunWon;
            GameEvents.BossHealthChanged += OnBossHealthChanged;
            GameEvents.BossPhaseChanged += OnBossPhaseChanged;
        }

        private void OnDisable()
        {
            GameEvents.PlayerHealthChanged -= OnHealthChanged;
            GameEvents.WaveStarted -= OnWaveStarted;
            GameEvents.SoulCaught -= OnSoulCaught;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.RunWon -= OnRunWon;
            GameEvents.BossHealthChanged -= OnBossHealthChanged;
            GameEvents.BossPhaseChanged -= OnBossPhaseChanged;
        }

        private void OnHealthChanged(float current, float max)
        {
            health = current;
            maxHealth = max;
        }

        private void OnWaveStarted(int number, float duration)
        {
            wave = number;
            waveEndTime = Time.time + duration;
        }

        private void OnSoulCaught(Vector2 position) => soulsCaught++;

        private void OnPlayerDied() => banner = $"YOU DIED - reached wave {wave}, souls caught: {soulsCaught}";

        private void OnBossHealthChanged(float current, float max)
        {
            bossHealth = current;
            bossMaxHealth = max;
        }

        private void OnBossPhaseChanged(int phase) => bossPhase = phase;

        private void OnRunWon() => banner = $"VICTORY - souls caught: {soulsCaught}";

        private void OnGUI()
        {
            GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);

            GUILayout.BeginArea(new Rect(10f, 10f, 360f, 140f), GUI.skin.box);
            GUILayout.Label($"HP {health:0}/{maxHealth:0}   Wisps {wallet.Amount}");
            string time = bossPhase > 0 ? $"BOSS phase {bossPhase}: {bossHealth:0}/{bossMaxHealth:0}"
                : $"Time {Mathf.Max(0f, waveEndTime - Time.time):0}s";
            GUILayout.Label($"Wave {wave}   {time}   Souls {soulsCaught}");
            if (!string.IsNullOrEmpty(banner)) GUILayout.Label(banner);
            GUILayout.EndArea();

            if (shop.IsOpen) DrawShop();
        }

        private void DrawShop()
        {
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            GUILayout.BeginArea(new Rect(width * 0.5f - 330f, 60f, 660f, height - 80f), GUI.skin.box);
            GUILayout.Label($"SHOP - next wave {shop.Wave} - wisps: {wallet.Amount}");

            foreach (ShopOffer offer in shop.Offers)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(offer.IsSold ? "(sold)" : $"{offer.Name} - {shop.GetPrice(offer)}\n{offer.Description}",
                    GUILayout.Width(440f));
                GUI.enabled = shop.CanBuy(offer);
                if (GUILayout.Button("Buy")) shop.TryBuy(offer);
                GUI.enabled = !offer.IsSold;
                if (GUILayout.Button(offer.IsLocked ? "Unlock" : "Lock")) shop.ToggleLock(offer);
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button($"Reroll ({shop.RerollCost})")) shop.TryReroll();
            if (GUILayout.Button($"Healing potion +50% ({shop.PotionPrice})")) shop.TryBuyPotion();
            GUILayout.EndHorizontal();

            GUILayout.Label("Weapons:");
            for (int i = weapons.Weapons.Count - 1; i >= 0; i--)
            {
                WeaponBase weapon = weapons.Weapons[i];
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{weapon.Data.DisplayName} {WeaponData.LevelName(weapon.Level)}", GUILayout.Width(440f));
                if (GUILayout.Button($"Sell ({shop.GetSellPrice(weapon)})")) shop.Sell(weapon);
                GUILayout.EndHorizontal();
            }

            GUILayout.Label("Stats: " + DescribeStats());
            if (GUILayout.Button("NEXT WAVE")) shop.Continue();
            GUILayout.EndArea();
        }

        private string DescribeStats()
        {
            var text = new System.Text.StringBuilder();
            foreach (StatType stat in System.Enum.GetValues(typeof(StatType)))
                text.Append($"{stat.DisplayName()} {stats.Get(stat):0.##}{(stat.IsPercent() ? "%" : "")}  ");
            return text.ToString();
        }
    }
}
