using UnityEngine;

namespace Padik.Combat
{
    [CreateAssetMenu(
        menuName = "Padik/Weapons/Melee Weapon",
        fileName = "MeleeWeapon")]
    public sealed class MeleeWeaponConfig : ScriptableObject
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
    }
}