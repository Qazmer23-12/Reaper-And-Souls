using System;
using UnityEngine;

namespace ReaperAndSouls.Core
{
    /// <summary>One sound effect: random clip variants, volume and pitch spread. Pure data, played by the AudioManager.</summary>
    [Serializable]
    public class SoundEffect
    {
        [Tooltip("One clip is picked at random each time. Leave empty for silence.")]
        [SerializeField] private AudioClip[] clips = Array.Empty<AudioClip>();
        [SerializeField, Range(0f, 1f)] private float volume = 1f;
        [Tooltip("Random pitch offset: 0.1 = pitch between 0.9 and 1.1.")]
        [SerializeField, Range(0f, 0.5f)] private float pitchVariation = 0.1f;
        [Tooltip("Minimum seconds between two plays, so many identical sounds in one moment do not stack.")]
        [SerializeField, Min(0f)] private float minInterval = 0.05f;

        public bool IsEmpty => clips == null || clips.Length == 0;
        public float Volume => volume;
        public float MinInterval => minInterval;

        public AudioClip PickClip() => IsEmpty ? null : clips[UnityEngine.Random.Range(0, clips.Length)];

        public float PickPitch() => 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation);
    }
}
