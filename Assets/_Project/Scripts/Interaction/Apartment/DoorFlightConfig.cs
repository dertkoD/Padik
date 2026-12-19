using UnityEngine;

namespace Padik.Interaction
{
    [CreateAssetMenu(menuName = "Padik/Combat/Door Flight", fileName = "DoorFlightConfig")]
    public sealed class DoorFlightConfig : ScriptableObject
    {
        [field: Header("Launch")]
        [field: SerializeField, Min(0.01f), Tooltip("Horizontal launch speed in Unity units per second.")]
        public float LaunchSpeed { get; private set; } = 18f;
        [field: SerializeField, Min(0f), Tooltip("Initial upward speed in Unity units per second.")]
        public float UpwardSpeed { get; private set; } = 2.5f;
        [field: SerializeField, Tooltip("Pitch, yaw, and roll speeds in degrees per second relative to the launch direction.")]
        public Vector3 AngularVelocity { get; private set; } = new(80f, 150f, 15f);

        [field: Header("Impact")]
        [field: SerializeField, Min(0.01f), Tooltip("Enemy health removed by one impact during a flight.")]
        public float Damage { get; private set; } = 15f;
        [field: SerializeField, Min(0f), Tooltip("Stun duration in scaled seconds after a door impact.")]
        public float StunDuration { get; private set; } = 1.5f;
        [field: SerializeField, Min(0f), Tooltip("Initial enemy knockback speed in Unity units per second.")]
        public float KnockbackSpeed { get; private set; } = 12f;
        [field: SerializeField, Min(0.01f), Tooltip("Minimum incoming door speed in Unity units per second that can deal damage.")]
        public float MinimumImpactSpeed { get; private set; } = 4f;
        [field: SerializeField, Min(0.01f), Tooltip("Maximum damage window in scaled seconds after the door is kicked.")]
        public float MaxActiveDuration { get; private set; } = 2f;
    }
}
