using UnityEngine;

namespace Padik.UI
{
    [DefaultExecutionOrder(50)]
    [DisallowMultipleComponent]
    public sealed class BillboardView : MonoBehaviour
    {
        private const float MinimumDirectionSquared = 0.000001f;
        private const float DirectionAlignment = 0.99999f;

        [SerializeField] private Transform targetCamera;

        private Transform visual;
        private Vector3 previousOffset;
        private Vector3 previousDirection;

        private void Awake() => visual = transform;

        private void LateUpdate()
        {
            if (targetCamera == null)
                return;

            Vector3 offset = visual.position - targetCamera.position;
            offset.y = 0f;
            Vector3 forward = visual.forward;
            if (offset == previousOffset && Vector3.Dot(forward, previousDirection) >= DirectionAlignment
                && visual.up.y >= DirectionAlignment)
                return;

            previousOffset = offset;
            if (offset.sqrMagnitude <= MinimumDirectionSquared)
                return;

            // SpriteRenderer and the world-space label present their fronts along local -Z.
            previousDirection = offset.normalized;
            if (Vector3.Dot(forward, previousDirection) < DirectionAlignment || visual.up.y < DirectionAlignment)
                visual.rotation = Quaternion.LookRotation(previousDirection, Vector3.up);
        }
    }
}
