using System;
using UnityEngine;

namespace ReaperAndSouls.Audio
{
    public enum VolumeChannel
    {
        Music,
        Sfx
    }

    /// <summary>Player volume settings (0..1), saved in PlayerPrefs. UI changes them, the AudioManager applies them.</summary>
    public static class VolumeSettings
    {
        private const float DefaultVolume = 0.8f;

        public static event Action<VolumeChannel, float> Changed;

        public static float Get(VolumeChannel channel) => PlayerPrefs.GetFloat(Key(channel), DefaultVolume);

        public static void Set(VolumeChannel channel, float value)
        {
            value = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(Key(channel), value);
            PlayerPrefs.Save();
            Changed?.Invoke(channel, value);
        }

        /// <summary>Linear slider value to mixer decibels (0 = silent at -80 dB).</summary>
        public static float ToDecibels(float value) => value > 0.0001f ? Mathf.Log10(value) * 20f : -80f;

        private static string Key(VolumeChannel channel) => "Volume." + channel;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetEvents() => Changed = null;
    }
}
