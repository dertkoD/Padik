using UnityEngine;

namespace Padik.Safezones
{
    [CreateAssetMenu(menuName = "Padik/Safezone/Safezone Config")]
    public sealed class SafezoneConfig : ScriptableObject
    {
        [Header("Protection")]
        [SerializeField, Min(0f), Tooltip("Energy units restored once per entry. PlayerEnergy caps the result at its maximum.")]
         private float energyRestore = 100f;
        [SerializeField, Tooltip("Suspends automatic energy drain while the player is inside this active zone.")]
        private bool suspendAutoDrain = true;
        [SerializeField, Tooltip("Blocks enemy movement into this active zone and protects a player inside it from enemy attacks.")]
        private bool protectFromEnemies = true;
        [SerializeField, Tooltip("Protects a player inside this active zone from the swallowed-space volume. Stair boundaries stay lethal.")]
        private bool protectFromDeathzone = true;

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
        
        [SerializeField, Min(0f)]
        [Tooltip("Energy restored the first time the player pets this cat.")]
        private float petEnergyRestore = 25f;

        
        public float PetEnergyRestore => petEnergyRestore;
        public float EnergyRestore => energyRestore;
        public bool SuspendAutoDrain => suspendAutoDrain;
        public bool ProtectFromEnemies => protectFromEnemies;
        public bool ProtectFromDeathzone => protectFromDeathzone;
        public Color MarkerColor => markerColor;
        public float MarkerSize => markerSize;
        public Color LightColor => lightColor;
        public float LightIntensity => lightIntensity;
        public float LightRange => lightRange;
        public bool CastShadows => castShadows;
    }
}
