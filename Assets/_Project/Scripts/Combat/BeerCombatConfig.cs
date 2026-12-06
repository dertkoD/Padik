using UnityEngine;

namespace Padik.Inventory
{
    [CreateAssetMenu(menuName = "Padik/Combat/Beer", fileName = "BeerCombatConfig")]
    public sealed class BeerCombatConfig : ScriptableObject
    {
        [field: Header("Bottle")]
        [field: SerializeField, Min(0.1f), Tooltip("Initial throw speed in Unity units per scaled second.")]
        public float ThrowSpeed { get; private set; } = 22f;
        [field: SerializeField, Min(0.1f), Tooltip("Time in scaled seconds before a missed bottle expires.")]
        public float BottleLifetime { get; private set; } = 4f;
        [field: SerializeField, Min(0.1f), Tooltip("Health points removed by a direct bottle hit.")]
        public float DirectDamage { get; private set; } = 4f;
        [field: SerializeField, Min(0f), Tooltip("Duration of stun on a direct bottle hit in scaled seconds.")]
        public float DirectStunDuration { get; private set; } = 2f;

        [field: Header("Burp")]
        [field: SerializeField, Min(0.1f), Tooltip("Delay in scaled seconds between throwing the bottle and the burp at the player.")]
        public float BurpDelay { get; private set; } = 0.5f;
        [field: SerializeField, Min(0.1f), Tooltip("Range of the burp overlap in Unity units, measured from the player's capsule center.")]
        public float BurpRadius { get; private set; } = 6f;
        [field: SerializeField, Min(0f), Tooltip("Maximum vertical separation from the burp center in Unity units.")]
        public float BurpVerticalRange { get; private set; } = 2.5f;
        [field: SerializeField, Min(0f), Tooltip("Duration of burp stun in scaled seconds.")]
        public float BurpStunDuration { get; private set; } = 3f;
        [field: SerializeField, Min(0f), Tooltip("Initial horizontal burp knockback speed in Unity units per scaled second.")]
        public float BurpPushSpeed { get; private set; } = 18f;
    }
}
