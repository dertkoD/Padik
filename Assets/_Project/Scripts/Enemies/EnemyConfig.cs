using UnityEngine;

namespace Padik.Enemies
{
    [CreateAssetMenu(menuName = "Padik/Combat/Enemy", fileName = "EnemyConfig")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [field: SerializeField, Min(0.01f)] public float MaxHealth { get; private set; } = 30f;
        [field: SerializeField, Min(0.01f)] public float MovementSpeed { get; private set; } = 7f;
        [field: SerializeField, Min(0.01f)] public float DetectionDistance { get; private set; } = 20f;
        [field: SerializeField, Range(1f, 360f)] public float FieldOfView { get; private set; } = 120f;
        [field: SerializeField, Min(0.02f)] public float DetectionInterval { get; private set; } = 0.15f;
        [field: SerializeField, Min(0f)] public float AlertDuration { get; private set; } = 0.25f;
        [field: SerializeField, Min(0.01f)] public float AttackDamage { get; private set; } = 10f;
        [field: SerializeField, Min(0.01f)] public float AttackRange { get; private set; } = 5f;
        [field: SerializeField, Range(1f, 180f)] public float AttackArc { get; private set; } = 70f;
        [field: SerializeField, Min(0.01f)] public float AttackWindup { get; private set; } = 0.75f;
        [field: SerializeField, Min(0.02f)] public float AttackRecovery { get; private set; } = 1f;
        [field: SerializeField, Min(0.01f)] public float AttackDisplay { get; private set; } = 0.10f;
        [field: SerializeField, Min(0.01f)] public float HitReactionDuration { get; private set; } = 0.15f;
        [field: SerializeField, Min(0.01f)] public float MinimumHitReactionInterval { get; private set; } = 0.65f;
        [field: SerializeField, Min(0f)] public float EnergyReward { get; private set; } = 20f;
        [field: SerializeField, Min(0.01f)] public float MaximumPursuitDistance { get; private set; } = 14f;
        [field: SerializeField, Min(0.15f)] public float UnreachableTimeout { get; private set; } = 1.25f;
    }
}
