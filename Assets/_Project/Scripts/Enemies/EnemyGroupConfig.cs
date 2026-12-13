using UnityEngine;

namespace Padik.Enemies
{
    [CreateAssetMenu(menuName = "Padik/Combat/Enemy Group", fileName = "EnemyGroupConfig")]
    public sealed class EnemyGroupConfig : ScriptableObject
    {
        [field: Header("Attack slots")]
        [field: SerializeField, Min(1), Tooltip("Maximum number of enemies in this group allowed to pursue, wind up, strike, or recover at the same time.")]
        public int MaximumActiveAttackers { get; private set; } = 2;

        [field: SerializeField, Min(0f), Tooltip("Scaled seconds before retrying after abandoning a blocked or unreachable pursuit. A fresh sighting is required after this delay.")]
        public float SlotRetryDelay { get; private set; } = 1f;

        [field: Header("Waiting")]
        [field: SerializeField, Min(0f), Tooltip("Preferred distance from the target in Unity units while waiting for an attack slot.")]
        public float WaitingDistance { get; private set; } = 6.5f;

        [field: SerializeField, Min(0f), Tooltip("Preferred minimum horizontal center-to-center spacing in Unity units. Enemy capsule sizes still apply.")]
        public float MinimumEnemySeparation { get; private set; } = 2.2f;

        [field: SerializeField, Tooltip("RGBA tint of the enemy's existing sprite while waiting for an attack slot.")]
        public Color WaitingColor { get; private set; } = new(0.65f, 0.27f, 0.08f, 1f);

        [field: Header("Aggression")]
        [field: SerializeField, Tooltip("Alerts living members in this group when an ally spots the target, is hit by the target, or is explicitly made hostile.")]
        public bool ShareAggression { get; private set; } = true;
        
        [field: SerializeField, Range(5f, 60f), Tooltip("Degrees around the player per waiting move.")]
        public float WaitingOrbitAngle { get; private set; } = 25f;

        [field: SerializeField, Min(0f), Tooltip("Seconds to pause between waiting moves.")]
        public float WaitingOrbitPause { get; private set; } = 0.6f;
    }
}
