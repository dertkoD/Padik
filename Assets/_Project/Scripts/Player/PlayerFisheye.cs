using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Padik.Player
{
    [DefaultExecutionOrder(25)]
    [DisallowMultipleComponent]
    public sealed class PlayerFisheye : MonoBehaviour
    {
        [SerializeField] private PlayerFisheyeConfig config;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Volume distortionVolume;

        private VolumeProfile profileInstance;
        private LensDistortion distortion;
        private bool requested;
        private float blend;

        public float BlendFieldOfView(float normalFieldOfView, float forwardAmount)
        {
            if (blend == 0f)
                return normalFieldOfView;

            float fisheyeFieldOfView = Mathf.Lerp(config.IdleFieldOfView, config.ForwardFieldOfView, forwardAmount);
            return Mathf.Lerp(normalFieldOfView, fisheyeFieldOfView, blend);
        }

        private void OnEnable()
        {
            ResetMode();
            input.OnToggleFisheye += Toggle;
        }

        private void OnDisable()
        {
            input.OnToggleFisheye -= Toggle;
            ResetMode();
        }

        private void OnDestroy()
        {
            if (profileInstance == null)
                return;

            if (distortionVolume != null)
                distortionVolume.profile = null;
            Destroy(distortion);
            Destroy(profileInstance);
        }

        private void Toggle()
        {
            if (!config.Enabled)
                return;

            if (profileInstance == null)
            {
                profileInstance = distortionVolume.profile;
                if (profileInstance.TryGet(out distortion))
                {
                    distortion.intensity.Override(config.Intensity);
                    distortion.xMultiplier.Override(config.HorizontalMultiplier);
                    distortion.yMultiplier.Override(config.VerticalMultiplier);
                    distortion.center.Override(config.Center);
                    distortion.scale.Override(config.Scale);
                }
            }

            if (distortion != null)
                requested = !requested;
        }

        private void Update()
        {
            if (!config.Enabled)
            {
                if (requested || blend != 0f)
                    ResetMode();
                return;
            }

            float target = requested ? 1f : 0f;
            if (blend == target)
                return;

            blend = Mathf.MoveTowards(blend, target, Time.deltaTime / config.TransitionDuration);
            distortionVolume.weight = blend;
        }

        private void ResetMode()
        {
            requested = false;
            blend = 0f;
            distortionVolume.weight = 0f;
        }
    }
}
