using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(
        menuName = "Padik/Weapons/Melee Weapon",
        fileName = "MeleeWeapon")]
    public sealed class MeleeWeaponConfig : ScriptableObject, IProjectileConfig
    {
        [Header("General")]
        [Min(1), Tooltip("Successful hits before the weapon breaks.")]
        public int durability = 3;

        [Tooltip("Allows blocking while holding this weapon.")]
        public bool canBlock;

        [Tooltip("Starting idle animation.")]
        public string idle = "IdleRight";

        [Header("Attacks")]
        [Tooltip("Sequence of regular attacks.")]
        public MeleeAttack[] attacks = { new MeleeAttack() };

        [Header("Finisher")]
        [Tooltip("Use a special attack on the last charge.")]
        public bool useFinisher;

        [Tooltip("Special final attack.")]
        public MeleeAttack finisher = new MeleeAttack();

        [Header("Weapon Movement")]
        [Min(0f), Tooltip("Walking bob amplitude.")]
        public float bob = 12f;

        [Min(0f), Tooltip("Walking animation frequency.")]
        public float strideRate = 1.65f;

        [Min(0f), Tooltip("Weapon movement when turning.")]
        public float sway = 19f;

        [Header("Audio")]
        [Range(0f, 1f), Tooltip("Weapon sound volume.")]
        public float volume = 0.7f;

        [field: Header("Quick Throw")]
        [field: SerializeField, Tooltip("Allow a right-click throw between swings when a matching projectile is available.")]
        public bool CanThrow { get; private set; }

        [field: SerializeField, Min(0f), Tooltip("Enemy health points removed by the first projectile impact.")]
        public float ThrowDamage { get; private set; } = 15f;
        [field: SerializeField, Min(0f), Tooltip("Stun applied to a surviving enemy in game seconds.")]
        public float ThrowStunDuration { get; private set; } = 0.75f;
        [field: SerializeField, Min(0.01f), Tooltip("Initial speed along the aim direction in Unity units per game second.")]
        public float ThrowSpeed { get; private set; } = 26f;
        [field: SerializeField, Min(0.01f), Tooltip("Maximum travel distance along the curved path in Unity units.")]
        public float MaximumThrowDistance { get; private set; } = 20f;
        [field: SerializeField, Min(0f), Tooltip("Extra upward launch speed in Unity units per game second.")]
        public float ThrowUpwardSpeed { get; private set; } = 2.5f;
        [field: SerializeField, Min(0f), Tooltip("Downward acceleration of the projectile in Unity units per game second squared.")]
        public float ThrowGravityAcceleration { get; private set; } = 20f;
        [field: SerializeField, Tooltip("Local rotation speed of the projectile in degrees per game second.")]
        public Vector3 ThrowAngularVelocity { get; private set; } = new(0f, 0f, 720f);
        [field: SerializeField, Min(0.01f), Tooltip("Radius of the sphere swept along the flight path in Unity units.")]
        public float ThrowCollisionRadius { get; private set; } = 0.085f;

        float IProjectileConfig.ThrowSpeed(float charge) => ThrowSpeed;
        float IProjectileConfig.ThrowDistance(float charge) => MaximumThrowDistance;
    }
}
