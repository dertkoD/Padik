using UnityEngine;

namespace Padik.Player
{
    [CreateAssetMenu(menuName = "Padik/Player/Movement Config")]
    public sealed class PlayerMovementConfig : ScriptableObject
    {
        [SerializeField, Min(0f), Tooltip("Horizontal speed at full movement input, in Unity units per second.")]
        private float movementSpeed = 15f;

        [SerializeField, Min(0.01f), Tooltip("Minimum downward speed while grounded, in Unity units per second. Keeps the controller in contact at low ground speeds.")]
        private float minimumGroundStickSpeed = 2f;

        public float MovementSpeed => movementSpeed;
        public float MinimumGroundStickSpeed => minimumGroundStickSpeed;
    }
}
