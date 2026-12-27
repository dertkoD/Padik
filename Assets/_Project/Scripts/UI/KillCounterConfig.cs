using UnityEngine;

namespace Padik.UI
{
    [CreateAssetMenu(menuName = "Padik/UI/Kill Counter Config")]
    public sealed class KillCounterConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Show the kill counter and its visual feedback.")]
        private bool enabled = true;

        [SerializeField, Tooltip("Resting color of the kill counter text.")]
        private Color normalColor = new Color32(255, 243, 220, 255);

        [SerializeField, Tooltip("Accent color on a kill, floating increment, and multikill text.")]
        private Color highlightColor = new Color32(246, 196, 85, 255);

        [SerializeField, Min(1f), Tooltip("Scale multiplier at the start of the digit punch.")]
        private float punchScale = 1.35f;

        [SerializeField, Tooltip("Initial digit tilt in degrees on a kill.")]
        private float rotation = 5f;

        [SerializeField, Min(.01f), Tooltip("Real-time seconds for digits to settle after a kill, including hitstop.")]
        private float animationDuration = .25f;

        [SerializeField, Min(.01f), Tooltip("Real-time seconds before the floating increment disappears.")]
        private float floatingTextLifetime = .5f;

        [SerializeField, Min(0f), Tooltip("Maximum real-time seconds between kills in the same visual streak.")]
        private float multikillWindow = 2f;

        [SerializeField, Min(.01f), Tooltip("Real-time seconds the multikill message stays on screen.")]
        private float multikillTextDuration = 1.5f;

        public bool Enabled => enabled;
        public Color NormalColor => normalColor;
        public Color HighlightColor => highlightColor;
        public float PunchScale => punchScale;
        public float Rotation => rotation;
        public float AnimationDuration => animationDuration;
        public float FloatingTextLifetime => floatingTextLifetime;
        public float MultikillWindow => multikillWindow;
        public float MultikillTextDuration => multikillTextDuration;
    }
}
