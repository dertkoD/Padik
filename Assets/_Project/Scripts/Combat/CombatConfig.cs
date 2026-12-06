using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Combat Config")]
    public sealed class CombatConfig : ScriptableObject
    {
        [Header("Light attack")]
        [SerializeField, Tooltip("Health points dealt by a landed light attack."), Min(0f)] private float lightDamage = 10f;
        [SerializeField, Tooltip("Scaled seconds before another attack can begin after a light attack."), Min(0f)] private float lightRecovery = 0.25f;
        [Header("Heavy attack")]
        [SerializeField, Tooltip("Health points dealt by a landed heavy attack."), Min(0f)] private float heavyDamage = 20f;
        [SerializeField, Tooltip("Energy units spent when committing a heavy attack, even if it misses."), Min(0f)] private float heavyEnergyCost = 5f;
        [SerializeField, Tooltip("Scaled seconds the attack button must be held to charge a heavy attack."), Min(0.01f)] private float heavyCharge = 1f;
        [SerializeField, Tooltip("Scaled seconds before another attack can begin after a heavy attack."), Min(0f)] private float heavyRecovery = 0.65f;
        [Header("Block")]
        [SerializeField, Tooltip("Energy units spent per scaled second while blocking."), Min(0f)] private float blockEnergyPerSecond = 5f;
        [SerializeField, Tooltip("Full horizontal angle in degrees inside which the block catches normal attacks."), Range(0f, 180f)] private float frontalBlockAngle = 120f;
        [Header("Hit detection")]
        [SerializeField, Tooltip("Maximum melee reach in Unity units from the camera."), Min(0.01f)] private float attackRange = 5.5f;
        [SerializeField, Tooltip("Radius in Unity units of the melee sweep. Larger values are more forgiving."), Min(0.01f)] private float attackRadius = 0.65f;

        public float LightDamage => lightDamage;
        public float LightRecovery => lightRecovery;
        public float HeavyDamage => heavyDamage;
        public float HeavyEnergyCost => heavyEnergyCost;
        public float HeavyCharge => heavyCharge;
        public float HeavyRecovery => heavyRecovery;
        public float BlockEnergyPerSecond => blockEnergyPerSecond;
        public float FrontalBlockAngle => frontalBlockAngle;
        public float AttackRange => attackRange;
        public float AttackRadius => attackRadius;
    }
}
