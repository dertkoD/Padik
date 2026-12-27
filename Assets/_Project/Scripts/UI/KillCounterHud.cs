using Padik.Combat;
using TMPro;
using UnityEngine;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class KillCounterHud : MonoBehaviour
    {
        [SerializeField] private KillCounter counter;
        [SerializeField] private KillCounterConfig config;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private TextMeshProUGUI number;
        [SerializeField] private TextMeshProUGUI floatingText;
        [SerializeField] private TextMeshProUGUI multikillText;

        private const float FloatRise = 29f;
        private const float FloatGap = 16f;

        private RectTransform digits;
        private RectTransform floating;
        private RectTransform multikill;
        private Vector2 floatingOrigin;
        private Vector2 floatingStart;
        private double lastKillTime;
        private double multikillTime;
        private int killFrame;
        private int previousKills;
        private int frameKills;
        private int streak;
        private bool animating;

        private void Awake()
        {
            digits = number.rectTransform;
            floating = floatingText.rectTransform;
            multikill = multikillText.rectTransform;
            floatingOrigin = floating.anchoredPosition;
        }

        private void OnEnable()
        {
            previousKills = counter.Kills;
            lastKillTime = double.NegativeInfinity;
            multikillTime = double.NegativeInfinity;
            killFrame = -1;
            streak = 0;
            animating = false;

            label.enabled = config.Enabled;
            label.color = WithOpacity(config.NormalColor, 0.84f);
            number.enabled = config.Enabled;
            number.SetText("{0:0}", previousKills);
            ApplyPunch(1f);
            floatingText.enabled = false;
            multikillText.enabled = false;
            counter.OnKillsChanged += ShowKill;
        }

        private void OnDisable() => counter.OnKillsChanged -= ShowKill;

        private void ShowKill(int total)
        {
            int added = total - previousKills;
            previousKills = total;
            if (!config.Enabled)
                return;

            double now = Time.unscaledTimeAsDouble;
            streak = now - lastKillTime <= config.MultikillWindow ? streak + added : added;
            lastKillTime = now;

            int frame = Time.frameCount;
            frameKills = frame == killFrame ? frameKills + added : added;
            killFrame = frame;
            number.SetText("{0:0}", total);
            floatingStart = floatingOrigin;
            floatingStart.x -= number.preferredWidth * config.PunchScale + FloatGap;
            floatingText.SetText("+{0:0}", frameKills);
            floatingText.enabled = true;

            if (streak >= 2)
            {
                multikillText.SetText(streak == 2 ? "DOUBLE KILL!" : streak == 3 ? "TRIPLE KILL!" : "MULTI KILL!");
                multikillTime = now;
                multikillText.enabled = true;
            }

            animating = true;
            Animate(now);
        }

        private void Update()
        {
            if (animating)
                Animate(Time.unscaledTimeAsDouble);
        }

        private void Animate(double now)
        {
            float elapsed = (float)(now - lastKillTime);
            float punch = Mathf.Clamp01(elapsed / config.AnimationDuration);
            float rise = Mathf.Clamp01(elapsed / config.FloatingTextLifetime);
            ApplyPunch(punch);

            floatingText.enabled = rise < 1f;
            if (floatingText.enabled)
            {
                floating.anchoredPosition = floatingStart + Vector2.up * (FloatRise * rise);
                floatingText.color = WithOpacity(config.HighlightColor, 1f - Mathf.SmoothStep(0f, 1f, rise));
            }

            float burstElapsed = (float)(now - multikillTime);
            float burst = Mathf.Clamp01(burstElapsed / config.MultikillTextDuration);
            multikillText.enabled = burst < 1f;
            if (multikillText.enabled)
            {
                float pop = Mathf.Clamp01(burstElapsed / config.AnimationDuration);
                float scale = pop < .4f
                    ? Mathf.SmoothStep(.86f, 1.22f, pop / .4f)
                    : Mathf.SmoothStep(1.22f, 1f, (pop - .4f) / .6f);
                multikill.localScale = Vector3.one * scale;
                multikill.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(5f, 2f, pop));
                float fade = Mathf.InverseLerp(.58f, 1f, burst);
                multikillText.color = WithOpacity(config.HighlightColor, 1f - Mathf.SmoothStep(0f, 1f, fade));
            }

            animating = punch < 1f || floatingText.enabled || multikillText.enabled;
        }

        private void ApplyPunch(float progress)
        {
            float settle = EaseOutBack(progress);
            digits.localScale = Vector3.one * Mathf.LerpUnclamped(config.PunchScale, 1f, settle);
            digits.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(config.Rotation, 0f, settle));
            number.color = Color.Lerp(config.HighlightColor, config.NormalColor, progress);
        }

        private static float EaseOutBack(float progress)
        {
            const float overshoot = 1.45f;
            float t = progress - 1f;
            return 1f + (overshoot + 1f) * t * t * t + overshoot * t * t;
        }

        private static Color WithOpacity(Color color, float opacity)
        {
            color.a *= opacity;
            return color;
        }
    }
}
