using ReaperAndSouls.Core;
using UnityEngine;

namespace ReaperAndSouls.Audio
{
    /// <summary>All music, game sound effects and audio tuning. Weapon attack sounds live in each WeaponData.</summary>
    [CreateAssetMenu(menuName = "Reaper & Souls/Audio Data", fileName = "AudioData")]
    public class AudioData : ScriptableObject
    {
        [Header("Music")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip arenaMusic;
        [SerializeField] private AudioClip bossMusic;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.7f;
        [Tooltip("Seconds to fade between two music tracks.")]
        [SerializeField, Min(0f)] private float crossfadeTime = 1.5f;

        [Header("Sound effects")]
        [SerializeField] private SoundEffect soulCaught = new();
        [Tooltip("Any enemy takes damage from a normal hit.")]
        [SerializeField] private SoundEffect enemyHit = new();
        [Tooltip("Played instead of Enemy Hit when the hit is a crit.")]
        [SerializeField] private SoundEffect critHit = new();
        [SerializeField] private SoundEffect wispCollected = new();
        [Tooltip("Buying an offer or a potion.")]
        [SerializeField] private SoundEffect purchase = new();
        [SerializeField] private SoundEffect shopReroll = new();
        [Tooltip("Any UI button press.")]
        [SerializeField] private SoundEffect uiClick = new();
        [SerializeField] private SoundEffect waveStart = new();
        [SerializeField] private SoundEffect playerHurt = new();
        [SerializeField] private SoundEffect playerDied = new();
        [Tooltip("Boss enters phase 2 or 3.")]
        [SerializeField] private SoundEffect bossPhase = new();
        [SerializeField] private SoundEffect bossDefeated = new();
        [SerializeField] private SoundEffect victory = new();

        [Header("Mixing")]
        [Tooltip("How many sound effects can play at the same time; the oldest is cut when all are busy.")]
        [SerializeField, Min(1)] private int sfxVoices = 16;

        public float MusicVolume => musicVolume;
        public float CrossfadeTime => crossfadeTime;
        public SoundEffect SoulCaught => soulCaught;
        public SoundEffect EnemyHit => enemyHit;
        public SoundEffect CritHit => critHit;
        public SoundEffect WispCollected => wispCollected;
        public SoundEffect Purchase => purchase;
        public SoundEffect ShopReroll => shopReroll;
        public SoundEffect UIClick => uiClick;
        public SoundEffect WaveStart => waveStart;
        public SoundEffect PlayerHurt => playerHurt;
        public SoundEffect PlayerDied => playerDied;
        public SoundEffect BossPhase => bossPhase;
        public SoundEffect BossDefeated => bossDefeated;
        public SoundEffect Victory => victory;
        public int SfxVoices => sfxVoices;

        public AudioClip GetMusic(MusicTrack track) => track switch
        {
            MusicTrack.Menu => menuMusic,
            MusicTrack.Arena => arenaMusic,
            MusicTrack.Boss => bossMusic,
            _ => null
        };
    }
}
