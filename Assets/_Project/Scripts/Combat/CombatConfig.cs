using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Combat Config")]
    public sealed class CombatConfig : ScriptableObject
    {
        [Header("Light attack")]
        [SerializeField, Tooltip("Health points dealt by a landed light attack."), Min(0f)] private float lightDamage = 10f;
        [SerializeField, Tooltip("Cooldown in scaled seconds after executing a light attack."), Min(0f)] private float lightRecovery = 0.2f;
        [Header("Uppercut")]
        [SerializeField, Min(0.01f), Tooltip("Unscaled seconds to fully charge an uppercut. Release the attack button to execute it.")]
        private float uppercutChargeDuration = 0.35f;
        [SerializeField, Min(0f), Tooltip("Enemy health points lost on a successful uppercut.")]
        private float uppercutDamage = 8f;
        [SerializeField, Min(0.01f), Tooltip("Initial upward speed in Unity units per scaled second when an uppercut launches an enemy.")]
        private float uppercutLaunchSpeed = 7.5f;
        [SerializeField, Min(0.01f), Tooltip("Downward acceleration in Unity units per scaled second squared until the launched enemy lands.")]
        private float uppercutGravity = 14f;
        [SerializeField, Min(0f), Tooltip("Scaled seconds before the next attack is allowed after an uppercut.")]
        private float uppercutRecovery = 0.25f;
        [Header("Kick")]
        [SerializeField, Tooltip("Combat damage units dealt by a kick."), Min(0f)] private float kickDamage = 20f;
        [SerializeField, Tooltip("Scaled seconds before the next kick is allowed, measured from the last attempt that executed."), Min(0f)] private float kickCooldown = 1.5f;
        [SerializeField, Tooltip("Recovery in scaled seconds after a kick."), Min(0f)] private float kickRecovery = 0.4f;
        [SerializeField, Tooltip("Health points lost by an enemy struck by a foe knocked back by a kick."), Min(0f)] private float enemyCollisionDamage = 15f;
        [SerializeField, Tooltip("Scaled seconds of stun for each surviving enemy in a kick knockback collision."), Min(0f)] private float enemyCollisionStunDuration = 0.75f;
        [SerializeField, Tooltip("Scaled seconds of stun when a kicked enemy is stopped or slowed by a solid obstacle."), Min(0f)] private float wallCollisionStunDuration = 0.75f;
        [SerializeField, Tooltip("Initial horizontal kick speed in Unity units per scaled second for an enemy outside uppercut flight."), Min(0f)]
        private float kickKnockbackSpeed = 16f;
        [SerializeField, Tooltip("Initial horizontal kick speed in Unity units per scaled second while an enemy is airborne from an uppercut. Vertical velocity is preserved."), Min(0f)]
        private float airborneKickKnockbackSpeed = 20f;
        [Header("Block")]
        [SerializeField, Tooltip("Full horizontal angle in degrees inside which the block catches normal attacks."), Range(0f, 180f)] private float frontalBlockAngle = 120f;
        [SerializeField, Tooltip("Number of front hits that can be absorbed before the next eligible hit breaks the block."), Min(1)] private int maximumBlockCharges = 2;
        [SerializeField, Tooltip("Scaled seconds when attacking and blocking are disabled after a block break."), Min(0f)] private float blockBreakStunDuration = 0.5f;
        [Header("Hit detection")]
        [SerializeField, Tooltip("Maximum melee reach in Unity units from the camera."), Min(0.01f)] private float attackRange = 5.5f;
        [SerializeField, Tooltip("Radius in Unity units of the melee sweep. Larger values are more forgiving."), Min(0.01f)] private float attackRadius = 0.65f;

        public float LightDamage => lightDamage;
        public float LightRecovery => lightRecovery;
        public float UppercutChargeDuration => uppercutChargeDuration;
        public float UppercutDamage => uppercutDamage;
        public float UppercutLaunchSpeed => uppercutLaunchSpeed;
        public float UppercutGravity => uppercutGravity;
        public float UppercutRecovery => uppercutRecovery;
        public float KickDamage => kickDamage;
        public float KickCooldown => kickCooldown;
        public float KickRecovery => kickRecovery;
        public float EnemyCollisionDamage => enemyCollisionDamage;
        public float EnemyCollisionStunDuration => enemyCollisionStunDuration;
        public float WallCollisionStunDuration => wallCollisionStunDuration;
        public float KickKnockbackSpeed => kickKnockbackSpeed;
        public float AirborneKickKnockbackSpeed => airborneKickKnockbackSpeed;
        public float FrontalBlockAngle => frontalBlockAngle;
        public int MaximumBlockCharges => Mathf.Max(1, maximumBlockCharges);
        public float BlockBreakStunDuration => blockBreakStunDuration;
        public float AttackRange => attackRange;
        public float AttackRadius => attackRadius;
    }
}
