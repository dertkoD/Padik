using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Blood Hit", fileName = "BloodHitConfig")]
    public sealed class BloodHitConfig : ScriptableObject
    {
        [Header("Burst size")]
        [SerializeField, Min(1), Tooltip("Particles per hit that deals damage below the strong-hit threshold.")]
        private int standardParticles = 40;
        [SerializeField, Min(1), Tooltip("Particles per hit that deals damage at or above the strong-hit threshold.")]
        private int strongParticles = 80;
        [SerializeField, Min(0.01f), Tooltip("Attack damage in enemy health points required for the strong burst. A lethal hit uses damage before clamping it to remaining health.")]
        private float strongHitDamage = 20f;

        [Header("Punch direction")]
        [SerializeField, Min(0f), Tooltip("Unitless sideways contribution relative to forward spray. Higher values send blood farther across the screen, away from the attacking hand.")]
        private float punchLateralWeight = 2f;

        public float PunchLateralWeight => punchLateralWeight;

        public int GetParticleCount(float attackDamage) =>
            attackDamage >= strongHitDamage ? strongParticles : standardParticles;
    }
}
