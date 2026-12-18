using System.Collections.Generic;
using UnityEngine;

namespace Padik.Player
{
    [DefaultExecutionOrder(31)]
    [DisallowMultipleComponent]
    public sealed class PlayerRadialBlur : MonoBehaviour
    {
        [SerializeField] private PlayerGameFeelConfig config;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private Camera outputCamera;

        // Renderer assets have no scene references. Only explicitly registered gameplay cameras get the pass.
        private static readonly Dictionary<Camera, PlayerRadialBlur> Sources = new();
        private float amount;
        private float forwardTime;

        private void OnEnable()
        {
            amount = 0f;
            forwardTime = 0f;
            Sources[outputCamera] = this;
        }

        private void OnDisable()
        {
            if (Sources.TryGetValue(outputCamera, out var source) && source == this)
                Sources.Remove(outputCamera);
            amount = 0f;
            forwardTime = 0f;
        }

        private void Update()
        {
            if (!config.RadialBlurEnabled)
            {
                amount = 0f;
                forwardTime = 0f;
                return;
            }

            float speed = Vector3.Dot(movement.GroundedVelocity, movement.transform.forward);
            float elapsed = Time.unscaledDeltaTime;
            float delay = config.RadialBlurActivationDelay;
            bool movingForward = speed > config.MovementDeadZone;
            forwardTime = movingForward ? Mathf.Min(delay, forwardTime + elapsed) : 0f;
            float target = movingForward && forwardTime >= delay ? Mathf.Clamp01(speed / movement.MovementSpeed) : 0f;
            float duration = target > amount ? config.RadialBlurFadeIn : config.RadialBlurFadeOut;
            amount = Mathf.MoveTowards(amount, target, elapsed / duration);
        }

        internal static bool TryGetSettings(Camera camera, out Vector4 settings)
        {
            if (Sources.TryGetValue(camera, out var source) && source.config.RadialBlurEnabled)
            {
                var config = source.config;
                float strength = source.amount * config.RadialBlurIntensity;
                if (strength > 0f)
                {
                    settings = new Vector4(strength, config.RadialBlurClearRadius, config.RadialBlurSamples, 0f);
                    return true;
                }
            }

            settings = default;
            return false;
        }
    }
}
