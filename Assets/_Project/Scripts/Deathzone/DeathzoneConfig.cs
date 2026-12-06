using UnityEngine;

namespace Padik.Deathzone
{
    [CreateAssetMenu(menuName = "Padik/Deathzone/Deathzone Config")]
    public sealed class DeathzoneConfig : ScriptableObject
    {
        [Header("Presentation")]
        [SerializeField, Tooltip("Shared opaque black URP material for the stair boundary and the swallowed space.")]
        private Material blackMaterial;

        [SerializeField, Tooltip("Shows the black surface below the current landing. The hazard remains lethal when the surface is hidden.")]
        private bool showConsumedSpace = true;

        public Material BlackMaterial => blackMaterial;
        public bool ShowConsumedSpace => showConsumedSpace;
    }
}
