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
        [SerializeField] private Volume distortionVolume;

        private VolumeProfile profileInstance;
        private LensDistortion distortion;

        public float ResolveFieldOfView(float normalFieldOfView, float forwardAmount) =>
            distortionVolume.weight > 0f
                ? Mathf.Lerp(config.IdleFieldOfView, config.ForwardFieldOfView, forwardAmount)
                : normalFieldOfView;

        private void OnEnable()
        {
            distortionVolume.weight = 0f;
            if (!config.Enabled)
                return;

            if (profileInstance == null)
            {
                profileInstance = distortionVolume.profile;
                profileInstance.TryGet(out distortion);
            }

            if (distortion == null)
                return;

            distortion.intensity.Override(config.Intensity);
            distortion.xMultiplier.Override(config.HorizontalMultiplier);
            distortion.yMultiplier.Override(config.VerticalMultiplier);
            distortion.center.Override(config.Center);
            distortion.scale.Override(config.Scale);
            distortionVolume.weight = 1f;
        }

        private void OnDisable() => distortionVolume.weight = 0f;

        private void OnDestroy()
        {
            if (profileInstance == null)
                return;

            if (distortionVolume != null)
                distortionVolume.profile = null;
            Destroy(distortion);
            Destroy(profileInstance);
        }
    }
}
