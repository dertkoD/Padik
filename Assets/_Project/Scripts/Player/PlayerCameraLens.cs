using Unity.Cinemachine;
using UnityEngine;

namespace Padik.Player
{
    [DefaultExecutionOrder(30)]
    [DisallowMultipleComponent]
    public sealed class PlayerCameraLens : CinemachineExtension
    {
        [SerializeField] private PlayerCameraConfig config;
        [SerializeField] private PlayerGameFeelConfig gameFeel;
        [SerializeField] private CinemachineCamera firstPersonCamera;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private RectTransform handBobRoot;
        [SerializeField] private PlayerFisheye fisheye;

        private const float FullSwayCycle = 4f * Mathf.PI;
        private float phase;
        private float bobAmount;
        private float fovAmount;
        private Vector3 cameraBob;

        protected override void OnEnable() => ResetEffects();

        private void OnDisable() => ResetEffects();

        private void Update()
        {
            Vector3 velocity = movement.GroundedVelocity;
            float speed = velocity.magnitude;
            float deltaTime = Time.deltaTime;
            float movementFraction = speed > gameFeel.MovementDeadZone
                ? Mathf.Clamp01(speed / movement.MovementSpeed) : 0f;

            bobAmount = Mathf.MoveTowards(bobAmount, movementFraction, deltaTime / gameFeel.BobSettleDuration);
            if (movementFraction > 0f)
                phase = Mathf.Repeat(phase + 2f * Mathf.PI * gameFeel.BobFrequency * movementFraction * deltaTime, FullSwayCycle);
            else if (bobAmount == 0f)
                phase = 0f;

            Vector2 bob = new Vector2(Mathf.Sin(phase * 0.5f), Mathf.Sin(phase)) * bobAmount;
            cameraBob = gameFeel.HeadBobEnabled
                ? new Vector3(bob.x * gameFeel.HorizontalHeadBob, bob.y * gameFeel.VerticalHeadBob, 0f)
                : Vector3.zero;
            handBobRoot.anchoredPosition = gameFeel.HandsBobEnabled ? Vector2.Scale(bob, gameFeel.HandsBobAmplitude) : Vector2.zero;

            float forwardSpeed = Vector3.Dot(velocity, movement.transform.forward);
            float targetFov = gameFeel.DynamicFovEnabled && forwardSpeed > gameFeel.MovementDeadZone
                ? Mathf.Clamp01(forwardSpeed / movement.MovementSpeed) : 0f;
            fovAmount = Mathf.MoveTowards(fovAmount, targetFov, deltaTime / gameFeel.FovTransitionDuration);
            float normalFieldOfView = Mathf.Lerp(config.BaseFieldOfView, gameFeel.ForwardFieldOfView, fovAmount);
            firstPersonCamera.Lens.FieldOfView = fisheye != null
                ? fisheye.ResolveFieldOfView(normalFieldOfView, fovAmount) : normalFieldOfView;
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage,
            ref CameraState state, float deltaTime)
        {
            if (stage == CinemachineCore.Stage.Finalize && Application.isPlaying)
            {
                // Keep the combined visual translation within the eye's clearance inside the player capsule.
                Vector3 offset = state.PositionCorrection + state.RawOrientation * cameraBob;
                state.PositionCorrection = Vector3.ClampMagnitude(offset, gameFeel.MaximumCameraOffset);
            }
        }

        private void ResetEffects()
        {
            phase = bobAmount = fovAmount = 0f;
            cameraBob = Vector3.zero;
            if (firstPersonCamera != null && config != null)
                firstPersonCamera.Lens.FieldOfView = fisheye != null
                    ? fisheye.ResolveFieldOfView(config.BaseFieldOfView, 0f) : config.BaseFieldOfView;
            if (handBobRoot != null)
                handBobRoot.anchoredPosition = Vector2.zero;
        }
    }
}
