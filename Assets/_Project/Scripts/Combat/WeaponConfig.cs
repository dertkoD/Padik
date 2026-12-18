using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(menuName = "Padik/Combat/Weapon", fileName = "WeaponConfig")]
    public sealed class WeaponConfig : ScriptableObject
    {
        [field: Header("Melee")]
        [field: SerializeField, Min(0.01f), Tooltip("Enemy health points removed by a weapon melee hit.")]
        public float MeleeDamage { get; private set; } = 20f;
        [field: SerializeField, Min(0f), Tooltip("Enemy stun duration in scaled seconds after a successful melee hit.")]
        public float MeleeStunDuration { get; private set; } = 1f;
        [field: SerializeField, Min(0f), Tooltip("Scaled seconds before the player can attack again after weapon melee.")]
        public float MeleeRecovery { get; private set; } = 0.2f;
        [field: SerializeField, Min(1), Tooltip("Number of successful melee hits before the equipped weapon breaks. Misses do not count.")]
        public int MaximumMeleeUses { get; private set; } = 1;

        [field: Header("Throw")]
        [field: SerializeField, Min(0.01f), Tooltip("Initial speed along the aim direction in Unity units per scaled second.")]
        public float ThrowSpeed { get; private set; } = 26f;
        [field: SerializeField, Min(0f), Tooltip("Upward speed added at launch in Unity units per scaled second.")]
        public float ThrowUpwardSpeed { get; private set; } = 2.5f;
        [field: SerializeField, Min(0f), Tooltip("Downward acceleration in Unity units per scaled second squared.")]
        public float ThrowGravityAcceleration { get; private set; } = 20f;
        [field: SerializeField, Tooltip("Local pitch, yaw, and roll of the flying bottle in degrees per scaled second.")]
        public Vector3 ThrowAngularVelocity { get; private set; } = new(720f, 160f, 0f);
        [field: SerializeField, Min(0.01f), Tooltip("Radius in Unity units of the sphere swept along each flight step.")]
        public float ThrowCollisionRadius { get; private set; } = 0.085f;
        [field: SerializeField, Min(0.01f), Tooltip("Maximum distance in Unity units traveled along the flight path before the bottle expires.")]
        public float MaximumThrowDistance { get; private set; } = 20f;
        [field: SerializeField, Min(0f), Tooltip("Enemy health points removed on impact. Zero applies stun without damage.")]
        public float ThrowDamage { get; private set; }
        [field: SerializeField, Min(0f), Tooltip("Enemy stun duration in scaled seconds on projectile impact.")]
        public float ThrowStunDuration { get; private set; } = 1.5f;
    }
}
