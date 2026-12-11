using System;
using UnityEngine;

namespace ReaperAndSouls.Boss
{
    /// <summary>Components that are enabled only during one boss phase.</summary>
    [Serializable]
    public class PhaseBehaviours
    {
        [SerializeField] private Behaviour[] behaviours = Array.Empty<Behaviour>();

        public void SetEnabled(bool enabled)
        {
            foreach (Behaviour behaviour in behaviours)
                if (behaviour != null) behaviour.enabled = enabled;
        }
    }
}
