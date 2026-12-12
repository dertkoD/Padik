using UnityEngine;

namespace Padik.Player
{
    [CreateAssetMenu(menuName = "Padik/Player/Camera", fileName = "PlayerCameraConfig")]
    public sealed class PlayerCameraConfig : ScriptableObject
    {
        [Header("Lens")]
        [SerializeField, Range(1f, 179f), Tooltip("Vertical field of view in degrees for the first-person camera before any visual effects.")]
        private float baseFieldOfView = 60f;

        [Header("Mouse look")]
        [SerializeField, Min(0f), Tooltip("Degrees of view rotation per unit of mouse delta on both axes.")]
        private float mouseSensitivity = 0.12f;
        [SerializeField, Range(-89f, 0f), Tooltip("Upper view limit in pitch degrees. Negative angles look upward.")]
        private float minimumPitch = -85f;
        [SerializeField, Range(0f, 89f), Tooltip("Lower view limit in pitch degrees. Positive angles look downward.")]
        private float maximumPitch = 85f;

        public float BaseFieldOfView => baseFieldOfView;
        public float MouseSensitivity => mouseSensitivity;
        public float MinimumPitch => minimumPitch;
        public float MaximumPitch => maximumPitch;
    }
}
