using UnityEngine;

namespace Padik.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private PlayerMovementConfig config;

        private Transform playerTransform;
        private bool movementEnabled = true;
        private float fallSpeed;

        public Vector3 GroundedVelocity { get; private set; }
        public float MovementSpeed => config.MovementSpeed;

        private void Awake() => playerTransform = transform;

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
        }

        private void Update()
        {
            Vector2 direction = movementEnabled ? Vector2.ClampMagnitude(input.Move, 1f) : Vector2.zero;
            Vector3 horizontalVelocity = (playerTransform.right * direction.x + playerTransform.forward * direction.y)
                * config.MovementSpeed;
            float horizontalSpeed = horizontalVelocity.magnitude;

            float deltaTime = Time.deltaTime;
            float verticalSpeed;
            bool wasGrounded = characterController.isGrounded;
            if (wasGrounded)
            {
                fallSpeed = 0f;
                // Keep contact when walking downhill. The stair ramps are shallower than 45 degrees.
                verticalSpeed = -Mathf.Max(config.MinimumGroundStickSpeed, horizontalSpeed);
            }
            else
            {
                fallSpeed += Physics.gravity.y * deltaTime;
                verticalSpeed = fallSpeed;
            }

            Vector3 beforeMove = playerTransform.position;
            var collisions = characterController.Move((horizontalVelocity + Vector3.up * verticalSpeed) * deltaTime);
            GroundedVelocity = Vector3.zero;
            if (deltaTime > 0f && horizontalSpeed > 0f && (collisions & CollisionFlags.Below) != 0)
            {
                Vector3 displacement = playerTransform.position - beforeMove;
                displacement.y = 0f;
                GroundedVelocity = displacement / deltaTime;
            }
        }

        private void OnDisable() => GroundedVelocity = Vector3.zero;
    }
}
