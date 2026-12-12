using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Combat Config")]
    public sealed class CombatConfig : ScriptableObject
    {
        [Header("Light attack")]
        [SerializeField, Tooltip("Health points dealt by a landed light attack."), Min(0f)] private float lightDamage = 10f;
        [SerializeField, Tooltip("Cooldown in scaled seconds after executing a light attack."), Min(0f)] private float lightRecovery = 0.2f;
        [Header("Heavy attack")]
        [SerializeField, Tooltip("Health points dealt by a landed heavy attack."), Min(0f)] private float heavyDamage = 20f;
        [SerializeField, Tooltip("Hold duration in scaled seconds before the heavy attack executes automatically."), Min(0.01f)] private float heavyCharge = 0.7f;
        [SerializeField, Tooltip("Recovery in scaled seconds after executing a heavy attack."), Min(0f)] private float heavyRecovery = 0.4f;
        [Header("Block")]
        [SerializeField, Tooltip("Full horizontal angle in degrees inside which the block catches normal attacks."), Range(0f, 180f)] private float frontalBlockAngle = 120f;
        [SerializeField, Tooltip("Number of front hits that can be absorbed before the next eligible hit breaks the block."), Min(1)] private int maximumBlockCharges = 2;
        [SerializeField, Tooltip("Scaled seconds when attacking and blocking are disabled after a block break."), Min(0f)] private float blockBreakStunDuration = 0.5f;
        [Header("Hit detection")]
        [SerializeField, Tooltip("Maximum melee reach in Unity units from the camera."), Min(0.01f)] private float attackRange = 5.5f;
        [SerializeField, Tooltip("Radius in Unity units of the melee sweep. Larger values are more forgiving."), Min(0.01f)] private float attackRadius = 0.65f;

        public float LightDamage => lightDamage;
        public float LightRecovery => lightRecovery;
        public float HeavyDamage => heavyDamage;
        public float HeavyCharge => heavyCharge;
        public float HeavyRecovery => heavyRecovery;
        public float FrontalBlockAngle => frontalBlockAngle;
        public int MaximumBlockCharges => Mathf.Max(1, maximumBlockCharges);
        public float BlockBreakStunDuration => blockBreakStunDuration;
        public float AttackRange => attackRange;
        public float AttackRadius => attackRadius;
    }
}
