using Padik.Player;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Padik.Health
{
    [DisallowMultipleComponent]
    public sealed class PlayerDamageVignette : MonoBehaviour
    {
        [SerializeField] private PlayerGameFeelConfig config;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private Volume volume;
        [SerializeField, Tooltip("Transparent edge gradient behind the HUD. Used only for healing.")]
        private Image healingEdges;

        private VolumeProfile instanceProfile;
        private Vignette vignette;
        private int lastDamageFrame = -1;
        private float healingFadeStart;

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

            lastDamageFrame = Time.frameCount;
            HideHealing();
            vignette.color.Override(config.DamageVignetteColor);
            vignette.intensity.Override(config.DamageVignetteIntensity);
            volume.weight = 1f;
        }

        private void FlashHealing()
        {
            if (!config.HealingVignetteEnabled || health.IsDead || !healingEdges ||
                lastDamageFrame == Time.frameCount)
                return;

            healingEdges.color = config.HealingVignetteColor;
            healingEdges.enabled = true;
            healingEdges.canvasRenderer.SetAlpha(config.HealingVignetteIntensity);
            healingFadeStart = Time.unscaledTime + config.HealingVignetteHold;
        }

        private void Update()
        {
            if (volume.weight > 0f)
                volume.weight = config.DamageVignetteEnabled
                    ? Mathf.MoveTowards(volume.weight, 0f, Time.deltaTime / config.DamageVignetteFade)
                    : 0f;

            if (!healingEdges || !healingEdges.enabled)
                return;

            float elapsed = Time.unscaledTime - healingFadeStart;
            if (!config.HealingVignetteEnabled || elapsed >= config.HealingVignetteFade)
                HideHealing();
            else if (elapsed > 0f)
                healingEdges.canvasRenderer.SetAlpha(config.HealingVignetteIntensity *
                    (1f - Mathf.SmoothStep(0f, 1f, elapsed / config.HealingVignetteFade)));
        }

        private void HideHealing()
        {
            if (healingEdges)
                healingEdges.enabled = false;
        }

        private void Clear()
        {
            HideHealing();
            lastDamageFrame = -1;
            volume.weight = 0f;
        }
    }
}
