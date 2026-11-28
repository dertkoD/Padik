using System;
using UnityEngine;

namespace Padik.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private CharacterController characterController;
        [SerializeField, Min(0f)] private float movementSpeed = 11f;

        private const float MinForwardDistance = 0.0001f;
        private Transform playerTransform;
        private Vector3 footOffset;
        private bool movementEnabled = true;
        private float fallSpeed;

        // Reports the foot segment and the equivalent time spent moving at the configured speed.
        public event Action<Vector3, Vector3, float> OnMovementStep;

        private void Awake()
        {
            playerTransform = transform;
            footOffset = Vector3.up * (characterController.center.y - characterController.height * 0.5f);
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
        }

        private void Update()
        {
            Vector2 direction = movementEnabled ? Vector2.ClampMagnitude(input.Move, 1f) : Vector2.zero;
            Vector3 horizontalVelocity = (playerTransform.right * direction.x + playerTransform.forward * direction.y)
                * movementSpeed;
            float horizontalSpeed = horizontalVelocity.magnitude;

            float deltaTime = Time.deltaTime;
            float verticalSpeed;
            bool wasGrounded = characterController.isGrounded;
            if (wasGrounded)
            {
                fallSpeed = 0f;
                // Keep contact when walking downhill. The stair ramps are shallower than 45 degrees.
                verticalSpeed = -Mathf.Max(2f, horizontalSpeed);
            }
            else
            {
                fallSpeed += Physics.gravity.y * deltaTime;
                verticalSpeed = fallSpeed;
            }

            var listener = OnMovementStep;
            Vector3 start = listener != null ? playerTransform.position : default;
            CollisionFlags collision = characterController.Move((horizontalVelocity + Vector3.up * verticalSpeed) * deltaTime);
            if (listener == null)
                return;

            Vector3 end = playerTransform.position;
            float travelSeconds = 0f;
            if (horizontalSpeed > 0f &&
                (wasGrounded || (collision & CollisionFlags.Below) != 0))
            {
                float dx = end.x - start.x;
                float dz = end.z - start.z;
                // A blocked step can still drift sideways because of slope contact.
                float forwardDistance = (dx * horizontalVelocity.x + dz * horizontalVelocity.z) / horizontalSpeed;
                if (forwardDistance > MinForwardDistance)
                    travelSeconds = Mathf.Min(deltaTime, forwardDistance / movementSpeed);
            }

            listener(start + footOffset, end + footOffset, travelSeconds);
        }
    }
}
