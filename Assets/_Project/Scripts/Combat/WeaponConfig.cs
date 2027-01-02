using UnityEngine;
using UnityEngine.Serialization;

namespace Padik.Combat
{
    public enum WeaponKind { Bottle, Knife }

    [CreateAssetMenu(menuName = "Padik/Combat/Weapon", fileName = "WeaponConfig")]
    public sealed class WeaponConfig : ScriptableObject, IProjectileConfig
    {
        [field: Header("Weapon")]
        [field: SerializeField, Tooltip("Selects the input and presentation for this equipped weapon.")]
        public WeaponKind Kind { get; private set; }

        [field: Header("Melee")]
        [field: SerializeField, Min(0.01f), Tooltip("Enemy health points removed by a weapon melee hit.")]
        public float MeleeDamage { get; private set; } = 20f;
        [field: SerializeField, Min(0f), Tooltip("Enemy stun duration in scaled seconds after a successful melee hit.")]
        public float MeleeStunDuration { get; private set; } = 1f;
        [field: SerializeField, Min(0f), Tooltip("Scaled seconds before the player can attack again after weapon melee.")]
        public float MeleeRecovery { get; private set; } = 0.2f;
        [field: SerializeField, Min(1), Tooltip("Number of successful melee hits before the equipped weapon breaks. Misses do not count.")]
        public int MaximumMeleeUses { get; private set; } = 1;
        [field: SerializeField, Min(0f), Tooltip("Melee reach in Unity units. Zero uses the standard attack range from CombatConfig.")]
        public float MeleeRange { get; private set; }
        [field: SerializeField, Tooltip("Optional bleeding applied when a melee strike or knife throw damages an enemy.")]
        public BleedConfig Bleeding { get; private set; }

        [field: Header("Throw")]
        [field: SerializeField, FormerlySerializedAs("<ThrowSpeed>k__BackingField"), Min(0.01f),
            Tooltip("Initial forward speed in units per scaled second for quick throws and the start of a charged throw.")]
        public float MinThrowSpeed { get; private set; } = 26f;
        [field: SerializeField, Min(0.01f), Tooltip("Initial forward speed in units per scaled second when released at full charge.")]
        public float MaxThrowSpeed { get; private set; } = 32f;
        [field: SerializeField, Min(0f), Tooltip("Real seconds of continuous left mouse hold before releasing the weapon changes from melee to throwing.")]
        public float ThrowChargeDelay { get; private set; } = 0.65f;
        [field: SerializeField, Min(0.01f), Tooltip("Additional real seconds of holding needed to reach maximum throw speed and distance.")]
        public float ThrowChargeDuration { get; private set; } = 0.65f;
        [field: SerializeField, Min(0f), Tooltip("Upward speed added at launch in Unity units per scaled second.")]
        public float ThrowUpwardSpeed { get; private set; } = 2.5f;
        [field: SerializeField, Min(0f), Tooltip("Downward acceleration in Unity units per scaled second squared.")]
        public float ThrowGravityAcceleration { get; private set; } = 20f;
        [field: SerializeField, Tooltip("Local pitch, yaw, and roll of the flying weapon in degrees per scaled second.")]
        public Vector3 ThrowAngularVelocity { get; private set; } = new(720f, 160f, 0f);
        [field: SerializeField, Min(0.01f), Tooltip("Radius in Unity units of the sphere swept along each flight step.")]
        public float ThrowCollisionRadius { get; private set; } = 0.085f;
        [field: SerializeField, Min(0.01f), Tooltip("Maximum distance in Unity units traveled along the flight path before the projectile expires.")]
        public float MaximumThrowDistance { get; private set; } = 20f;
        [field: SerializeField, Min(0.01f), Tooltip("Maximum flight path length in Unity units for a fully charged throw.")]
        public float MaxChargedThrowDistance { get; private set; } = 24f;
        [field: SerializeField, Min(0f), Tooltip("Enemy health points removed on impact. Zero applies stun without damage.")]
        public float ThrowDamage { get; private set; }
        [field: SerializeField, Min(0f), Tooltip("Enemy stun duration in scaled seconds on projectile impact.")]
        public float ThrowStunDuration { get; private set; } = 1.5f;

        float IProjectileConfig.ThrowSpeed(float charge) => Mathf.Lerp(MinThrowSpeed, MaxThrowSpeed, charge);
        float IProjectileConfig.ThrowDistance(float charge) => Mathf.Lerp(MaximumThrowDistance, MaxChargedThrowDistance, charge);
    }
}
