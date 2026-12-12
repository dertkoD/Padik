using UnityEngine;

namespace Padik.Health
{
    [CreateAssetMenu(menuName = "Padik/Health/Player Health Config")]
    public sealed class PlayerHealthConfig : ScriptableObject
    {
        [Header("Health")]
        [SerializeField, Min(1), Tooltip("Maximum player health in whole HP. Also sets the number of HUD cells.")]
        private int maximumHealth = 10;

        [SerializeField, Min(1), Tooltip("Health in whole HP at level start or restart, capped at maximum health.")]
        private int startingHealth = 8;

        [Header("Incoming damage")]
        [SerializeField, Min(1), Tooltip("Combat damage units per 1 player HP. Positive fractions of an HP are rounded up.")]
        private int damageUnitsPerHealthPoint = 10;

        public int MaximumHealth => Mathf.Max(1, maximumHealth);
        public int StartingHealth => Mathf.Clamp(startingHealth, 1, MaximumHealth);
        public int DamageUnitsPerHealthPoint => Mathf.Max(1, damageUnitsPerHealthPoint);
    }
}
