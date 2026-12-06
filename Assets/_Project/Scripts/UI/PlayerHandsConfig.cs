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
            [Tooltip("Optional hand sprite while charging a heavy attack.")]
            public Sprite Charging;
            [Tooltip("Optional hand sprite while holding a block.")]
            public Sprite Blocking;
            [Tooltip("Optional hand sprite during a light attack.")]
            public Sprite LightAttack;
            [Tooltip("Optional hand sprite during a committed heavy attack.")]
            public Sprite HeavyAttack;
        }

        [Header("Sprites and color")]
        [SerializeField, Tooltip("Sprite set for the left hand, covering idle and optional combat poses.")] private HandSprites leftSprites;
        [SerializeField, Tooltip("Sprite set for the right hand, covering idle and optional combat poses.")] private HandSprites rightSprites;
        [SerializeField, Tooltip("Tint and opacity of the left hand image.")] private Color leftTint = new(0.3f, 0.62f, 0.6f);
        [SerializeField, Tooltip("Tint and opacity of the right hand image.")] private Color rightTint = new(0.8f, 0.49f, 0.3f);
        [Header("Poses")]
        [SerializeField, Tooltip("Left hand anchored X/Y position in reference canvas pixels at rest.")] private Vector2 leftIdle = new(-20f, 76f);
        [SerializeField, Tooltip("Right hand anchored X/Y position in reference canvas pixels at rest.")] private Vector2 rightIdle = new(20f, 76f);
        [SerializeField, Tooltip("Right hand anchored X/Y position in reference canvas pixels when the heavy attack is fully charged.")] private Vector2 rightCharged = new(55f, 34f);
        [SerializeField, Tooltip("Left hand anchored X/Y position in reference canvas pixels while blocking.")] private Vector2 leftBlock = new(86f, 169f);
        [SerializeField, Tooltip("Right hand anchored X/Y position in reference canvas pixels while blocking.")] private Vector2 rightBlock = new(-86f, 169f);
        [SerializeField, Tooltip("X/Y offset in reference canvas pixels at the peak of a light attack. X is mirrored for the right hand.")] private Vector2 lightDisplacement = new(116f, 106f);
        [SerializeField, Tooltip("Right hand X/Y offset in reference canvas pixels at the peak of a heavy attack.")] private Vector2 heavyDisplacement = new(-175f, 220f);
        [Header("Size and timing")]
        [SerializeField, Tooltip("Image width and height in reference canvas pixels before applying visual scale.")] private Vector2 handSize = new(132f, 148f);
        [SerializeField, Tooltip("Unitless multiplier applied to both hand images."), Min(0.01f)] private float visualScale = 1f;
        [SerializeField, Tooltip("Requested light animation duration in scaled seconds, capped by combat recovery."), Min(0.01f)] private float lightDuration = 0.25f;
        [SerializeField, Tooltip("Requested heavy animation duration in scaled seconds, capped by combat recovery."), Min(0.01f)] private float heavyDuration = 0.65f;
        [SerializeField, Tooltip("Fraction of the light animation spent extending the hand before it returns."), Range(0.05f, 0.95f)] private float lightExtensionFraction = 0.32f;
        [SerializeField, Tooltip("Fraction of the heavy animation spent extending the hand before it returns."), Range(0.05f, 0.95f)] private float heavyExtensionFraction = 0.28f;

        public HandSprites LeftSprites => leftSprites;
        public HandSprites RightSprites => rightSprites;
        public Color LeftTint => leftTint;
        public Color RightTint => rightTint;
        public Vector2 LeftIdle => leftIdle;
        public Vector2 RightIdle => rightIdle;
        public Vector2 RightCharged => rightCharged;
        public Vector2 LeftBlock => leftBlock;
        public Vector2 RightBlock => rightBlock;
        public Vector2 LightDisplacement => lightDisplacement;
        public Vector2 HeavyDisplacement => heavyDisplacement;
        public Vector2 HandSize => handSize * visualScale;
        public float LightDuration => lightDuration;
        public float HeavyDuration => heavyDuration;
        public float LightExtensionFraction => lightExtensionFraction;
        public float HeavyExtensionFraction => heavyExtensionFraction;
    }
}
