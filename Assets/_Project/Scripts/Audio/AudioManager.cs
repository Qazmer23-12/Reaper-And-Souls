using System.Collections;
using System.Collections.Generic;
using ReaperAndSouls.Core;
using UnityEngine;
using UnityEngine.Audio;

namespace ReaperAndSouls.Audio
{
    /// <summary>
    /// Plays music and sound effects in reaction to GameEvents, routes them through the AudioMixer
    /// and applies the player's volume settings. The prefab is placed in every scene, but only the first
    /// instance lives on across scene loads: a later copy hands over its scene's track and destroys itself,
    /// so clicks are not cut and music crossfades between menu, arena and boss.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const string MusicVolumeParameter = "MusicVolume";
        private const string SfxVolumeParameter = "SfxVolume";

        [SerializeField] private AudioData data;
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [Tooltip("Music for the scene this copy is placed in.")]
        [SerializeField] private MusicTrack startTrack = MusicTrack.Arena;

        private readonly List<AudioSource> sfxSources = new();
        private readonly Dictionary<SoundEffect, float> lastPlayTimes = new();
        private AudioSource activeMusic;
        private AudioSource fadingMusic;
        private Coroutine crossfade;
        private float lastPlayerHealth = float.NaN;
        private int nextVoice;

        private static AudioManager instance;

        private void Awake()
        {
            if (instance != null)
            {
                instance.EnterScene(startTrack);
                gameObject.SetActive(false); // no OnEnable/Start: the copy must not subscribe or play
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            activeMusic = CreateSource(musicGroup, true);
            fadingMusic = CreateSource(musicGroup, true);
            for (int i = 0; i < data.SfxVoices; i++) sfxSources.Add(CreateSource(sfxGroup, false));
        }

        // The mixer ignores SetFloat in Awake, so volumes are applied in Start.
        private void Start()
        {
            ApplyVolume(VolumeChannel.Music, VolumeSettings.Get(VolumeChannel.Music));
            ApplyVolume(VolumeChannel.Sfx, VolumeSettings.Get(VolumeChannel.Sfx));
            PlayMusic(startTrack);
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        // Clears stale state when Domain Reload is disabled in Enter Play Mode settings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance() => instance = null;

        // A new scene was loaded: forget the last run's health and switch to the scene's music.
        private void EnterScene(MusicTrack track)
        {
            lastPlayerHealth = float.NaN;
            PlayMusic(track);
        }

        private void OnEnable()
        {
            VolumeSettings.Changed += ApplyVolume;
            GameEvents.SoulCaught += OnSoulCaught;
            GameEvents.CurrencyCollected += OnCurrencyCollected;
            GameEvents.Purchased += OnPurchased;
            GameEvents.ShopRerolled += OnShopRerolled;
            GameEvents.UIClicked += OnUIClicked;
            GameEvents.EnemyDamaged += OnEnemyDamaged;
            GameEvents.WaveStarted += OnWaveStarted;
            GameEvents.WeaponAttacked += Play;
            GameEvents.PlayerHealthChanged += OnPlayerHealthChanged;
            GameEvents.PlayerDied += OnPlayerDied;
            GameEvents.BossPhaseChanged += OnBossPhaseChanged;
            GameEvents.BossDefeated += OnBossDefeated;
            GameEvents.RunWon += OnRunWon;
        }

        private void OnDisable()
        {
            VolumeSettings.Changed -= ApplyVolume;
            GameEvents.SoulCaught -= OnSoulCaught;
            GameEvents.CurrencyCollected -= OnCurrencyCollected;
            GameEvents.Purchased -= OnPurchased;
            GameEvents.ShopRerolled -= OnShopRerolled;
            GameEvents.UIClicked -= OnUIClicked;
            GameEvents.EnemyDamaged -= OnEnemyDamaged;
            GameEvents.WaveStarted -= OnWaveStarted;
            GameEvents.WeaponAttacked -= Play;
            GameEvents.PlayerHealthChanged -= OnPlayerHealthChanged;
            GameEvents.PlayerDied -= OnPlayerDied;
            GameEvents.BossPhaseChanged -= OnBossPhaseChanged;
            GameEvents.BossDefeated -= OnBossDefeated;
            GameEvents.RunWon -= OnRunWon;
        }

        /// <summary>Plays a sound effect on a free voice; skipped if the same sound played too recently.</summary>
        public void Play(SoundEffect sound)
        {
            if (sound == null || sound.IsEmpty) return;

            // Unscaled time: sounds also play in the shop, where the game is paused.
            float now = Time.unscaledTime;
            if (lastPlayTimes.TryGetValue(sound, out float last) && now - last < sound.MinInterval) return;
            lastPlayTimes[sound] = now;

            AudioSource source = PickVoice();
            source.clip = sound.PickClip();
            source.volume = sound.Volume;
            source.pitch = sound.PickPitch();
            source.Play();
        }

        /// <summary>Fades from the current music to the given track; None fades out.</summary>
        public void PlayMusic(MusicTrack track)
        {
            AudioClip clip = data.GetMusic(track);
            if (clip != null && clip == activeMusic.clip && activeMusic.isPlaying) return;

            (activeMusic, fadingMusic) = (fadingMusic, activeMusic);
            activeMusic.clip = clip;
            activeMusic.volume = 0f;
            if (clip != null) activeMusic.Play();

            if (crossfade != null) StopCoroutine(crossfade);
            crossfade = StartCoroutine(Crossfade());
        }

        private IEnumerator Crossfade()
        {
            float startFading = fadingMusic.volume;
            float duration = Mathf.Max(data.CrossfadeTime, 0.01f);
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / duration)
            {
                if (activeMusic.clip != null) activeMusic.volume = Mathf.Lerp(0f, data.MusicVolume, t);
                fadingMusic.volume = Mathf.Lerp(startFading, 0f, t);
                yield return null;
            }

            if (activeMusic.clip != null) activeMusic.volume = data.MusicVolume;
            fadingMusic.Stop();
            fadingMusic.clip = null;
            crossfade = null;
        }

        // Free voice first; when all are busy the next one in turn is cut.
        private AudioSource PickVoice()
        {
            foreach (AudioSource source in sfxSources)
                if (!source.isPlaying) return source;

            AudioSource oldest = sfxSources[nextVoice];
            nextVoice = (nextVoice + 1) % sfxSources.Count;
            return oldest;
        }

        private AudioSource CreateSource(AudioMixerGroup group, bool loop)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.outputAudioMixerGroup = group;
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void ApplyVolume(VolumeChannel channel, float value)
        {
            if (mixer == null) return;
            string parameter = channel == VolumeChannel.Music ? MusicVolumeParameter : SfxVolumeParameter;
            mixer.SetFloat(parameter, VolumeSettings.ToDecibels(value));
        }

        private void OnSoulCaught(Vector2 position) => Play(data.SoulCaught);

        private void OnCurrencyCollected(int value) => Play(data.WispCollected);

        private void OnPurchased() => Play(data.Purchase);

        private void OnShopRerolled() => Play(data.ShopReroll);

        private void OnUIClicked() => Play(data.UIClick);

        private void OnEnemyDamaged(Vector2 position, float amount, bool isCrit) => Play(isCrit ? data.CritHit : data.EnemyHit);

        private void OnWaveStarted(int wave, float duration) => Play(data.WaveStart);

        // Health only drops when the player is hit; the first value is the starting health.
        private void OnPlayerHealthChanged(float current, float max)
        {
            if (!float.IsNaN(lastPlayerHealth) && current < lastPlayerHealth && current > 0f) Play(data.PlayerHurt);
            lastPlayerHealth = current;
        }

        private void OnPlayerDied()
        {
            Play(data.PlayerDied);
            PlayMusic(MusicTrack.None);
        }

        // Phase 1 starts when the boss spawns: switch to boss music. Later phases get a sting.
        private void OnBossPhaseChanged(int phase)
        {
            if (phase == 1) PlayMusic(MusicTrack.Boss);
            else Play(data.BossPhase);
        }

        private void OnBossDefeated(Vector2 position)
        {
            Play(data.BossDefeated);
            PlayMusic(MusicTrack.Arena);
        }

        private void OnRunWon()
        {
            Play(data.Victory);
            PlayMusic(MusicTrack.None);
        }
    }
}
