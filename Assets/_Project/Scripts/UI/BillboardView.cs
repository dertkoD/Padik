using UnityEngine;
using UnityEngine.Rendering;

namespace Padik.UI
{
    [DefaultExecutionOrder(50)]
    [DisallowMultipleComponent]
    public sealed class BillboardView : MonoBehaviour
    {
        private const float MinimumDirectionSquared = 0.000001f;
        private const float DirectionAlignment = 0.99999f;

        [SerializeField] private Transform targetCamera;
        [SerializeField, Tooltip("Align a pickup sprite to the game camera, including pitch, before culling. Leave off for upright billboards.")]
        private bool alignToGameCamera;

        [SerializeField, Range(0f, 180f), Tooltip("Maximum turn in degrees from the authored world rotation near walls or props. 180 allows full camera alignment.")]
        private float maxCameraTurn = 180f;

        private Transform visual;
        private Vector3 previousOffset;
        private Vector3 previousDirection;

        private Quaternion authoredRotation;

        private void Awake()
        {
            visual = transform;
            authoredRotation = visual.rotation;
        }

        private void OnEnable()
        {
            if (alignToGameCamera)
                RenderPipelineManager.beginCameraRendering += AlignSprite;
        }

        private void OnDisable()
        {
            if (alignToGameCamera)
                RenderPipelineManager.beginCameraRendering -= AlignSprite;
        }

        private void AlignSprite(ScriptableRenderContext context, Camera camera)
        {
            if (camera.cameraType != CameraType.Game)
                return;

            Quaternion rotation = camera.transform.rotation;
            if (maxCameraTurn < 180f)
                rotation = Quaternion.RotateTowards(authoredRotation, rotation, maxCameraTurn);
            if (visual.rotation != rotation)
                visual.rotation = rotation;
        }

        private void LateUpdate()
        {
            if (alignToGameCamera || targetCamera == null)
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
