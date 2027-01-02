using UnityEngine;

namespace Padik.Rendering
{
    [CreateAssetMenu(menuName = "Padik/Rendering/Pickup Outline Config")]
    public sealed class PickupOutlineConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Show the outline on eligible pickups.")]
        private bool enabled = true;

        [SerializeField, ColorUsage(false), Tooltip("Outline color for weapon pickups.")]
        private Color weaponOutlineColor = new Color32(234, 198, 93, 255);

        [SerializeField, ColorUsage(false), Tooltip("Outline color for health pickups.")]
        private Color healthOutlineColor = new Color32(146, 217, 161, 255);

        [SerializeField, Range(0f, 8f), Tooltip("Outer outline width in pixels at 1920 by 1080. Scales with render height.")]
        private float outlineWidth = 3f;

        [SerializeField, Range(0f, 1f), Tooltip("Opacity applied to both outline colors.")]
        private float outlineOpacity = 1f;

        [Header("Soft Glow")]
        [SerializeField, Range(0f, 5f), Tooltip("Soft falloff outside the outline in pixels at 1920 by 1080. Set to zero to disable the glow.")]
        private float glowWidth = 3f;

        [SerializeField, Range(0f, 1f), Tooltip("Peak glow opacity as a fraction of the outline opacity, from 0 to 1.")]
        private float glowOpacity = 0.45f;

        public bool Enabled => enabled;
        public Color WeaponOutlineColor => weaponOutlineColor;
        public Color HealthOutlineColor => healthOutlineColor;
        public float OutlineWidth => outlineWidth;
        public float OutlineOpacity => outlineOpacity;
        public float GlowWidth => glowWidth;
        public float GlowOpacity => glowOpacity;
    }
}
