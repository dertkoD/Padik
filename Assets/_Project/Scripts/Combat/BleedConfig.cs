using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Bleeding", fileName = "BleedConfig")]
    public sealed class BleedConfig : ScriptableObject
    {
        [field: SerializeField, Min(0.01f), Tooltip("Enemy health points removed by each bleeding tick.")]
        public float DamagePerTick { get; private set; } = 5f;
        [field: SerializeField, Min(0.01f), Tooltip("Scaled seconds between ticks, including the delay before the first tick.")]
        public float TickInterval { get; private set; } = 0.5f;
        [field: SerializeField, Min(0.01f), Tooltip("Scaled seconds after application during which bleeding can deal damage.")]
        public float Duration { get; private set; } = 2f;
        [field: SerializeField, Min(0), Tooltip("Particles emitted by a successful tick. Zero disables the small blood burst.")]
        public int TickParticles { get; private set; } = 12;

        internal bool IsValid => float.IsFinite(DamagePerTick) && DamagePerTick > 0f
            && float.IsFinite(TickInterval) && TickInterval > 0f
            && float.IsFinite(Duration) && Duration > 0f;
    }
}
