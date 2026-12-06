using UnityEngine;

namespace Padik.Energy
{
    [CreateAssetMenu(menuName = "Padik/Energy/Auto Drain Config")]
    public sealed class EnergyAutoDrainConfig : ScriptableObject
    {
        private const float MinimumInterval = 0.01f;

        [Header("Automatic energy drain")]
        [SerializeField, Min(0f), Tooltip("Energy units removed per tick. Set to zero to stop automatic energy loss.")]
        private float drainAmount = 1f;

        [SerializeField, Min(MinimumInterval), Tooltip("Scaled gameplay seconds between ticks. Shorter intervals drain energy faster.")]
        private float drainInterval = 2f;

        [SerializeField, Tooltip("Enables automatic drain at the start of each run, including after a restart.")]
        private bool enabledAtRunStart = true;

        public float DrainAmount => float.IsFinite(drainAmount) ? Mathf.Max(0f, drainAmount) : 1f;
        public float DrainInterval => float.IsFinite(drainInterval) ? Mathf.Max(MinimumInterval, drainInterval) : 2f;
        public bool EnabledAtRunStart => enabledAtRunStart;
    }
}
