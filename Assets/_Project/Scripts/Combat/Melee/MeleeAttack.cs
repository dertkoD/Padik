using System;
using UnityEngine;

namespace Padik.Combat
{
    [Serializable]
    public sealed class MeleeAttack
    {
        [Header("Animation")]
        [Tooltip("Animator state used for this attack.")]
        public string animationState = "SwingRight";

        [Tooltip("Idle animation after the attack.")]
        public string idleAfter = "IdleLeft";

        [Tooltip("Attack starts from the right side.")]
        public bool fromRight = true;

        [Header("Damage")]
        [Min(0.01f), Tooltip("Damage per enemy.")]
        public float damage = 9f;

        [Min(0.1f), Tooltip("Attack range in Unity units.")]
        public float reach = 6f;

        [Range(1f, 180f), Tooltip("Attack angle in degrees.")]
        public float arc = 110f;

        [Header("Control")]
        [Min(0f), Tooltip("Enemy stun duration in seconds.")]
        public float stun = 0.25f;

        [Min(0f), Tooltip("Enemy knockback speed.")]
        public float push;

        [Min(0f), Tooltip("Defeated enemy slide distance.")]
        public float slide;

        [Header("Effects")]
        [Min(0f), Tooltip("Hitstop duration in seconds.")]
        public float hitstop;

        [Min(0f), Tooltip("Original effect hold duration.")]
        public float effectHold;

        [Tooltip("Effect animator state.")]
        public string effect = "TingRight";

        [Tooltip("Sound played on successful hit.")]
        public AudioClip sound;
    }
}