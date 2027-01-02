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
        private bool healing;

        private void Awake()
        {
            instanceProfile = volume.profile;
            instanceProfile.TryGet(out vignette);
        }

        private void OnEnable()
        {
            Clear();
            health.OnHealthLost += Flash;
            health.OnHealthRestored += FlashHealing;
            health.OnDied += Clear;
        }

        private void OnDisable()
        {
            health.OnHealthLost -= Flash;
            health.OnHealthRestored -= FlashHealing;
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

            healing = false;
            vignette.color.Override(config.DamageVignetteColor);
            vignette.intensity.Override(config.DamageVignetteIntensity);
            volume.weight = 1f;
        }

        private void FlashHealing()
        {
            if (!config.HealingVignetteEnabled || health.IsDead || vignette == null)
                return;

            // Never interrupt an active damage flash, regardless of event order.
            if (!healing && volume.weight > 0f)
                return;

            healing = true;
            vignette.color.Override(config.HealingVignetteColor);
            vignette.intensity.Override(config.HealingVignetteIntensity);
            volume.weight = 1f;
        }

        private void Update()
        {
            if (volume.weight <= 0f)
                return;

            bool effectEnabled = healing ? config.HealingVignetteEnabled : config.DamageVignetteEnabled;
            float fade = healing ? config.HealingVignetteFade : config.DamageVignetteFade;
            volume.weight = effectEnabled ? Mathf.MoveTowards(volume.weight, 0f, Time.deltaTime / fade) : 0f;
        }

        private void Clear()
        {
            healing = false;
            volume.weight = 0f;
        }
    }
}
