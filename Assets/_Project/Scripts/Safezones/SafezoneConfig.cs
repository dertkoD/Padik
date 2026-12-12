using UnityEngine;

namespace Padik.Safezones
{
    [CreateAssetMenu(menuName = "Padik/Safezone/Safezone Config")]
    public sealed class SafezoneConfig : ScriptableObject
    {
        [Header("Marker")]
        [SerializeField, Tooltip("RGBA tint of the safety marker sprite.")]
        private Color markerColor = new(0.92f, 0.59f, 0.30f, 1f);
        [SerializeField, Min(0.01f), Tooltip("Width and height of the square safety marker in Unity units.")]
        private float markerSize = 0.8f;

        [Header("Point light")]
        [SerializeField, Tooltip("RGB color of the local safety light.")]
        private Color lightColor = new(1f, 0.68f, 0.36f, 1f);
        [SerializeField, Min(0f), Tooltip("Unity Light intensity. Higher values brighten nearby surfaces.")]
        private float lightIntensity = 4f;
        [SerializeField, Min(0.01f), Tooltip("Point light range in Unity units. Match it to the visible size of the zone.")]
        private float lightRange = 4.5f;
        [SerializeField, Tooltip("Enables soft shadows for the point light. Leave disabled to avoid shadow-rendering cost.")]
        private bool castShadows;

        public Color MarkerColor => markerColor;
        public float MarkerSize => markerSize;
        public Color LightColor => lightColor;
        public float LightIntensity => lightIntensity;
        public float LightRange => lightRange;
        public bool CastShadows => castShadows;
    }
}
