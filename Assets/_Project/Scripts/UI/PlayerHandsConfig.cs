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
            public Sprite Idle;
            public Sprite Charging;
            public Sprite Blocking;
            public Sprite LightAttack;
            public Sprite HeavyAttack;
        }

        [SerializeField] private HandSprites leftSprites;
        [SerializeField] private HandSprites rightSprites;
        [SerializeField] private Color leftTint = new(0.3f, 0.62f, 0.6f);
        [SerializeField] private Color rightTint = new(0.8f, 0.49f, 0.3f);
        [SerializeField] private Vector2 leftIdle = new(-20f, 76f);
        [SerializeField] private Vector2 rightIdle = new(20f, 76f);
        [SerializeField] private Vector2 rightCharged = new(55f, 34f);
        [SerializeField] private Vector2 leftBlock = new(86f, 169f);
        [SerializeField] private Vector2 rightBlock = new(-86f, 169f);
        [SerializeField] private Vector2 lightDisplacement = new(116f, 106f);
        [SerializeField] private Vector2 heavyDisplacement = new(-175f, 220f);
        [SerializeField] private Vector2 handSize = new(132f, 148f);
        [SerializeField, Min(0.01f)] private float visualScale = 1f;
        [SerializeField, Min(0.01f)] private float lightDuration = 0.25f;
        [SerializeField, Min(0.01f)] private float heavyDuration = 0.65f;
        [SerializeField, Range(0.05f, 0.95f)] private float lightExtensionFraction = 0.32f;
        [SerializeField, Range(0.05f, 0.95f)] private float heavyExtensionFraction = 0.28f;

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
