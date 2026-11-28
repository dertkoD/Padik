using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Combat Config")]
    public sealed class CombatConfig : ScriptableObject
    {
        [SerializeField, Min(0f)] private float lightDamage = 10f;
        [SerializeField, Min(0f)] private float lightRecovery = 0.25f;
        [SerializeField, Min(0f)] private float heavyDamage = 20f;
        [SerializeField, Min(0f)] private float heavyEnergyCost = 5f;
        [SerializeField, Min(0.01f)] private float heavyCharge = 1f;
        [SerializeField, Min(0f)] private float heavyRecovery = 0.65f;
        [SerializeField, Min(0f)] private float blockEnergyPerSecond = 5f;
        [SerializeField, Range(0f, 180f)] private float frontalBlockAngle = 120f;
        [SerializeField, Min(0.01f)] private float attackRange = 5.5f;
        [SerializeField, Min(0.01f)] private float attackRadius = 0.65f;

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
