using UnityEngine;

namespace Padik.Player
{
    [CreateAssetMenu(menuName = "Padik/Player/Fisheye Experiment", fileName = "PlayerFisheyeConfig")]
    public sealed class PlayerFisheyeConfig : ScriptableObject
    {
        [field: Header("Experimental mode")]
        [field: SerializeField, Tooltip("Allow switching to fisheye with the ToggleFisheye input action. The player always starts in Normal mode.")]
        public bool Enabled { get; private set; } = true;
        [field: SerializeField, Range(1f, 179f), Tooltip("Vertical field of view in degrees when fisheye is active and the player is stationary.")]
        public float IdleFieldOfView { get; private set; } = 80f;
        [field: SerializeField, Range(1f, 179f), Tooltip("Vertical field of view in degrees at full forward speed with fisheye active.")]
        public float ForwardFieldOfView { get; private set; } = 92f;
        [field: SerializeField, Min(0.01f), Tooltip("Scaled seconds to switch the field of view and distortion between Normal and Fisheye.")]
        public float TransitionDuration { get; private set; } = 0.15f;

        [field: Header("URP lens distortion")]
        [field: SerializeField, Range(-1f, 1f), Tooltip("Signed URP distortion strength. Positive values give barrel distortion, and negative values give pincushion distortion.")]
        public float Intensity { get; private set; } = 0.35f;
        [field: SerializeField, Range(0f, 1f), Tooltip("Horizontal share of the distortion strength, from 0 (off) to 1 (full).")]
        public float HorizontalMultiplier { get; private set; } = 1f;
        [field: SerializeField, Range(0f, 1f), Tooltip("Vertical share of the distortion strength, from 0 (off) to 1 (full).")]
        public float VerticalMultiplier { get; private set; } = 1f;
        [field: SerializeField, Tooltip("Distortion center in normalized viewport coordinates. (0.5, 0.5) keeps the image centered on the crosshair.")]
        public Vector2 Center { get; private set; } = new(0.5f, 0.5f);
        [field: SerializeField, Range(0.01f, 5f), Tooltip("Screen scale in fisheye mode. Increase above 1 to crop the edges if they show distortion artifacts.")]
        public float Scale { get; private set; } = 1.08f;
    }
}
