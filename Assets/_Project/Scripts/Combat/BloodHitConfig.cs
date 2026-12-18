using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Blood Hit", fileName = "BloodHitConfig")]
    public sealed class BloodHitConfig : ScriptableObject
    {
        [Header("Burst size")]
        [SerializeField, Min(1), Tooltip("Number of particles emitted after a standard damaging hit.")]
        private int standardParticles = 20;
        [SerializeField, Min(1), Tooltip("Number of particles emitted after a strong damaging hit.")]
        private int strongParticles = 40;
        [SerializeField, Min(0.01f), Tooltip("Attack damage in enemy health points required for the strong burst. A lethal hit uses damage before clamping it to remaining health.")]
        private float strongHitDamage = 20f;

        public int GetParticleCount(float attackDamage) =>
            attackDamage >= strongHitDamage ? strongParticles : standardParticles;
    }
}
