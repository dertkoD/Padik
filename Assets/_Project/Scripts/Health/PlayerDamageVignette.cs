using Padik.Player;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Padik.Health
{
    [DisallowMultipleComponent]
    public sealed class PlayerDamageVignette : MonoBehaviour
    {
        [SerializeField] private PlayerGameFeelConfig config;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private Volume volume;

        private VolumeProfile instanceProfile;
        private Vignette vignette;

        private void Awake()
        {
            instanceProfile = volume.profile;
            instanceProfile.TryGet(out vignette);
        }

        private void OnEnable()
        {
            Clear();
            health.OnHealthLost += Flash;
            health.OnDied += Clear;
        }

        private void OnDisable()
        {
            health.OnHealthLost -= Flash;
            health.OnDied -= Clear;
            Clear();
        }

        private void OnDestroy()
        {
            if (volume != null)
                volume.profile = null;
            Destroy(vignette);
            Destroy(instanceProfile);
        }

        private void Flash()
        {
            if (!config.DamageVignetteEnabled || health.IsDead || vignette == null)
                return;

            vignette.color.Override(config.DamageVignetteColor);
            vignette.intensity.Override(config.DamageVignetteIntensity);
            volume.weight = 1f;
        }

        private void Update()
        {
            if (volume.weight > 0f)
                volume.weight = config.DamageVignetteEnabled
                    ? Mathf.MoveTowards(volume.weight, 0f, Time.deltaTime / config.DamageVignetteFade) : 0f;
        }

        private void Clear() => volume.weight = 0f;
    }
}
