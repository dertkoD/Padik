using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Combat Config")]
    public sealed class CombatConfig : ScriptableObject
    {
        [Header("Light attack")]
        [SerializeField, Tooltip("Health points dealt by a landed light attack."), Min(0f)] private float lightDamage = 10f;
        [SerializeField, Tooltip("Cooldown in scaled seconds after executing a light attack."), Min(0f)] private float lightRecovery = 0.2f;
        [Header("Kick")]
        [SerializeField, Tooltip("Combat damage units dealt by a kick."), Min(0f)] private float kickDamage = 20f;
        [SerializeField, Tooltip("Uninterrupted button hold in real seconds before the kick fires."), Min(0.01f)] private float kickCharge = 0.7f;
        [SerializeField, Tooltip("Recovery in scaled seconds after a kick."), Min(0f)] private float kickRecovery = 0.4f;
        [SerializeField, Tooltip("Enemy stun duration from a kick in scaled seconds."), Min(0f)] private float kickStunDuration = 0.75f;
        [SerializeField, Tooltip("Initial enemy knockback speed in Unity units per second."), Min(0f)] private float kickKnockbackSpeed = 12f;
        [SerializeField, Tooltip("Impulse in Newton-seconds applied to a kickable Rigidbody."), Min(0f)] private float kickObjectImpulse = 12f;
        [Header("Block")]
        [SerializeField, Tooltip("Full horizontal angle in degrees inside which the block catches normal attacks."), Range(0f, 180f)] private float frontalBlockAngle = 120f;
        [SerializeField, Tooltip("Number of front hits that can be absorbed before the next eligible hit breaks the block."), Min(1)] private int maximumBlockCharges = 2;
        [SerializeField, Tooltip("Scaled seconds when attacking and blocking are disabled after a block break."), Min(0f)] private float blockBreakStunDuration = 0.5f;
        [Header("Hit detection")]
        [SerializeField, Tooltip("Maximum melee reach in Unity units from the camera."), Min(0.01f)] private float attackRange = 5.5f;
        [SerializeField, Tooltip("Radius in Unity units of the melee sweep. Larger values are more forgiving."), Min(0.01f)] private float attackRadius = 0.65f;

        public float LightDamage => lightDamage;
        public float LightRecovery => lightRecovery;
        public float KickDamage => kickDamage;
        public float KickCharge => kickCharge;
        public float KickRecovery => kickRecovery;
        public float KickStunDuration => kickStunDuration;
        public float KickKnockbackSpeed => kickKnockbackSpeed;
        public float KickObjectImpulse => kickObjectImpulse;
        public float FrontalBlockAngle => frontalBlockAngle;
        public int MaximumBlockCharges => Mathf.Max(1, maximumBlockCharges);
        public float BlockBreakStunDuration => blockBreakStunDuration;
        public float AttackRange => attackRange;
        public float AttackRadius => attackRadius;
    }
}
