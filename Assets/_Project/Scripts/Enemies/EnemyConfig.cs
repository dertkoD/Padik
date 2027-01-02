using UnityEngine;

namespace Padik.Enemies
{
    [CreateAssetMenu(menuName = "Padik/Combat/Enemy", fileName = "EnemyConfig")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [field: Header("Health and movement")]
        [field: SerializeField, Tooltip("Starting and maximum health points for an enemy using this config."), Min(0.01f)] public float MaxHealth { get; private set; } = 30f;
        [field: SerializeField, Tooltip("Ground movement speed in Unity units per scaled second."), Min(0.01f)] public float MovementSpeed { get; private set; } = 7f;
        [field: SerializeField, Min(0.1f), Tooltip("Horizontal knockback deceleration in Unity units per scaled second squared.")]
        public float KnockbackDeceleration { get; private set; } = 16f;
        [field: Header("Navigation")]
        [field: SerializeField, Min(0.1f), Tooltip("Maximum search radius for a local NavMesh point at the character's feet, in world units.")]
        public float NavigationSampleRadius { get; private set; } = 1.6f;
        [field: SerializeField, Min(0.05f), Tooltip("Maximum vertical difference between the feet and the sampled floor. Keep below the floor spacing.")]
        public float NavigationHeightTolerance { get; private set; } = 1f;
        [field: SerializeField, Min(0.02f), Tooltip("Minimum scaled seconds between route updates for a moving target.")]
        public float PathRefreshInterval { get; private set; } = 0.22f;
        [field: SerializeField, Min(0.05f), Tooltip("Target displacement in world units that requires a new route.")]
        public float TargetRepathDistance { get; private set; } = 1f;
        [field: SerializeField, Min(0.05f), Tooltip("Scaled seconds to wait before retrying an incomplete or blocked path.")]
        public float PathRetryDelay { get; private set; } = 0.65f;
        [field: SerializeField, Min(0.05f), Tooltip("Scaled seconds without progress toward a corner before the enemy stops and retries.")]
        public float PathStuckTimeout { get; private set; } = 0.45f;
        [field: SerializeField, Min(0.02f), Tooltip("Horizontal distance at which a route corner is considered reached.")]
        public float CornerReachDistance { get; private set; } = 0.18f;
        [field: Header("Detection")]
        [field: SerializeField, Tooltip("Maximum sight distance in Unity units before the line-of-sight check."), Min(0.01f)] public float DetectionDistance { get; private set; } = 20f;
        [field: SerializeField, Tooltip("Full horizontal detection angle in degrees while idle."), Range(1f, 360f)] public float FieldOfView { get; private set; } = 120f;
        [field: SerializeField, Tooltip("Scaled seconds between perception samples. Shorter intervals make detection more responsive."), Min(0.02f)] public float DetectionInterval { get; private set; } = 0.15f;
        [field: SerializeField, Tooltip("Scaled seconds spent in the alert state before the enemy pursues or attacks."), Min(0f)] public float AlertDuration { get; private set; } = 0.25f;
        [field: Header("Attack")]
        [field: SerializeField, Tooltip("Combat damage units dealt by an unblocked attack. The player health config converts these units to HP."), Min(0.01f)] public float AttackDamage { get; private set; } = 10f;
        [field: SerializeField, Tooltip("Maximum horizontal strike reach in Unity units."), Min(0.01f)] public float AttackRange { get; private set; } = 5f;
        [field: SerializeField, Tooltip("Full horizontal strike angle around the direction locked when the enemy lunges, or when its windup begins for attacks without a lunge."), Range(1f, 180f)] public float AttackArc { get; private set; } = 70f;
        [field: SerializeField, Tooltip("Scaled seconds of telegraph before the enemy lunges or strikes."), Min(0.01f)] public float AttackWindup { get; private set; } = 0.75f;
        [field: SerializeField, Min(0f), Tooltip("Forward distance covered by the attack lunge. Zero disables the lunge.")]
        public float AttackLungeDistance { get; private set; }

        [field: SerializeField, Min(0.01f), Tooltip("Duration of the attack lunge in scaled seconds.")]
        public float AttackLungeDuration { get; private set; } = 0.13f;

        [field: SerializeField, Tooltip("Scaled seconds from a committed hit until another attack can begin."), Min(0.02f)] public float AttackRecovery { get; private set; } = 1f;
        [field: SerializeField, Tooltip("Scaled seconds the committed attack remains visible, within its recovery."), Min(0.01f)] public float AttackDisplay { get; private set; } = 0.10f;
        [field: Header("Reactions")]
        [field: SerializeField, Tooltip("Scaled seconds for the hit reaction."), Min(0.01f)] public float HitReactionDuration { get; private set; } = 0.15f;
        [field: SerializeField, Tooltip("Minimum scaled seconds between chase interruptions caused by player hits."), Min(0.01f)] public float MinimumHitReactionInterval { get; private set; } = 0.65f;
        [field: Header("Reward and pursuit")]
        [field: SerializeField, Tooltip("Maximum horizontal pursuit distance in Unity units from spawn."), Min(0.01f)] public float MaximumPursuitDistance { get; private set; } = 14f;
        [field: SerializeField, Tooltip("Scaled seconds without sight or progress before the enemy returns to spawn."), Min(0.15f)] public float UnreachableTimeout { get; private set; } = 1.25f;
    }
}
