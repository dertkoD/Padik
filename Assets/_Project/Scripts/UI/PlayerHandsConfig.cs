using System;
using UnityEngine;

namespace Padik.UI
{
    [CreateAssetMenu(menuName = "Padik/Combat/Player Hands", fileName = "PlayerHandsConfig")]
    public sealed class PlayerHandsConfig : ScriptableObject
    {
        [Serializable]
        public struct HandSprites
        {
            [Tooltip("Base hand sprite used in idle and as the fallback for optional poses.")]
            public Sprite Idle;
            [Tooltip("Optional hand sprite while holding a block.")]
            public Sprite Blocking;
            [Tooltip("Optional hand sprite during a light attack.")]
            public Sprite LightAttack;
        }

        [Header("Sprites and color")]
        [SerializeField, Tooltip("Sprite set for the left hand, covering idle and optional combat poses.")] private HandSprites leftSprites;
        [SerializeField, Tooltip("Sprite set for the right hand, covering idle and optional combat poses.")] private HandSprites rightSprites;
        [SerializeField, Tooltip("Tint and opacity of the left hand image.")] private Color leftTint = new(0.3f, 0.62f, 0.6f);
        [SerializeField, Tooltip("Tint and opacity of the right hand image.")] private Color rightTint = new(0.8f, 0.49f, 0.3f);
        [Header("Poses")]
        [SerializeField, Tooltip("Left hand anchored X/Y position in reference canvas pixels at rest.")] private Vector2 leftIdle = new(-20f, 76f);
        [SerializeField, Tooltip("Right hand anchored X/Y position in reference canvas pixels at rest.")] private Vector2 rightIdle = new(20f, 76f);
        [SerializeField, Tooltip("Left hand anchored X/Y position in reference canvas pixels while blocking.")] private Vector2 leftBlock = new(86f, 169f);
        [SerializeField, Tooltip("Right hand anchored X/Y position in reference canvas pixels while blocking.")] private Vector2 rightBlock = new(-86f, 169f);
        [SerializeField, Tooltip("X/Y offset in reference canvas pixels at the peak of a light attack. X is mirrored for the right hand.")] private Vector2 lightDisplacement = new(116f, 106f);
        [Header("Size and timing")]
        [SerializeField, Tooltip("Image width and height in reference canvas pixels before applying visual scale.")] private Vector2 handSize = new(132f, 148f);
        [SerializeField, Tooltip("Unitless multiplier applied to both hand images."), Min(0.01f)] private float visualScale = 1f;
        [SerializeField, Tooltip("Requested light animation duration in scaled seconds, capped by combat recovery."), Min(0.01f)] private float lightDuration = 0.2f;
        [SerializeField, Tooltip("Fraction of the light animation spent extending the hand before it returns."), Range(0.05f, 0.95f)] private float lightExtensionFraction = 0.32f;
        [Header("Uppercut")]
        [SerializeField, Tooltip("Offset in canvas pixels from the idle right hand at full uppercut charge.")]
        private Vector2 uppercutWindupOffset = new(4f, -50f);
        [SerializeField, Tooltip("Offset in canvas pixels from the idle right hand at the top of the uppercut.")]
        private Vector2 uppercutPeakOffset = new(-95f, 158f);
        [SerializeField, Min(0.01f), Tooltip("Uppercut hand animation length in scaled seconds, capped by the attack recovery.")]
        private float uppercutDuration = 0.23f;
        [SerializeField, Range(0.05f, 0.95f), Tooltip("Fraction of the uppercut animation spent swinging upward before the hand returns.")]
        private float uppercutExtensionFraction = 0.26f;
        [Header("Kick")]
        [SerializeField, Tooltip("Sprite used for the first-person kick leg.")] private Sprite kickLegSprite;
        [SerializeField, Tooltip("Tint and opacity of the kick leg image.")] private Color kickLegTint = new(0.25f, 0.29f, 0.38f, 1f);
        [SerializeField, Tooltip("Width and height of the kick leg image in reference canvas pixels.")] private Vector2 kickLegSize = new(88f, 178f);
        [SerializeField, Tooltip("Kick leg starting and ending position in reference canvas pixels.")] private Vector2 kickLegRest = new(25f, -100f);
        [SerializeField, Tooltip("Kick leg position at full extension in reference canvas pixels.")] private Vector2 kickLegExtended = new(-15f, 172f);
        [SerializeField, Tooltip("Kick animation duration in scaled seconds, capped by the kick recovery."), Min(0.01f)] private float kickDuration = 0.32f;
        [SerializeField, Tooltip("Fraction of the kick animation spent extending the leg."), Range(0.05f, 0.95f)] private float kickExtensionFraction = 0.3f;
        [Header("Weapon")]
        [SerializeField, Tooltip("Right hand X/Y offset in reference canvas pixels at the peak of a weapon melee swing.")]
        private Vector2 weaponSwingDisplacement = new(-158f, 82f);
        [SerializeField, Tooltip("Right hand X/Y offset in reference canvas pixels at the release of a thrown weapon.")]
        private Vector2 weaponThrowDisplacement = new(-98f, 126f);
        [SerializeField, Min(0.01f), Tooltip("Duration of the right hand throw gesture in scaled seconds.")]
        private float weaponThrowDuration = 0.18f;
        [SerializeField, Tooltip("Right hand X/Y offset in reference canvas pixels while the bottle is held at full throw charge.")]
        private Vector2 bottleChargeDisplacement = new(86f, -42f);
        [SerializeField, Tooltip("Right hand rotation in degrees at full bottle throw charge.")]
        private float bottleChargeTilt = 24f;
        [SerializeField, Tooltip("Right hand X/Y offset in reference canvas pixels at the peak of a knife thrust.")]
        private Vector2 knifeThrustDisplacement = new(-64f, 122f);
        [SerializeField, Tooltip("Right hand rotation in degrees at the peak of a knife thrust.")]
        private float knifeThrustTilt = -24f;

        public HandSprites LeftSprites => leftSprites;
        public HandSprites RightSprites => rightSprites;
        public Color LeftTint => leftTint;
        public Color RightTint => rightTint;
        public Vector2 LeftIdle => leftIdle;
        public Vector2 RightIdle => rightIdle;
        public Vector2 LeftBlock => leftBlock;
        public Vector2 RightBlock => rightBlock;
        public Vector2 LightDisplacement => lightDisplacement;
        public Vector2 HandSize => handSize * visualScale;
        public float LightDuration => lightDuration;
        public float LightExtensionFraction => lightExtensionFraction;
        public Vector2 UppercutWindupOffset => uppercutWindupOffset;
        public Vector2 UppercutPeakOffset => uppercutPeakOffset;
        public float UppercutDuration => uppercutDuration;
        public float UppercutExtensionFraction => uppercutExtensionFraction;
        public Sprite KickLegSprite => kickLegSprite;
        public Color KickLegTint => kickLegTint;
        public Vector2 KickLegSize => kickLegSize;
        public Vector2 KickLegRest => kickLegRest;
        public Vector2 KickLegExtended => kickLegExtended;
        public float KickDuration => kickDuration;
        public float KickExtensionFraction => kickExtensionFraction;
        public Vector2 WeaponSwingDisplacement => weaponSwingDisplacement;
        public Vector2 WeaponThrowDisplacement => weaponThrowDisplacement;
        public float WeaponThrowDuration => weaponThrowDuration;
        public Vector2 BottleChargeDisplacement => bottleChargeDisplacement;
        public float BottleChargeTilt => bottleChargeTilt;
        public Vector2 KnifeThrustDisplacement => knifeThrustDisplacement;
        public float KnifeThrustTilt => knifeThrustTilt;
    }
}
