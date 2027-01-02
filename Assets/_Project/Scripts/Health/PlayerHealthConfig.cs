using UnityEngine;

namespace Padik.Health
{
    [CreateAssetMenu(menuName = "Padik/Health/Player Health Config")]
    public sealed class PlayerHealthConfig : ScriptableObject
    {
        [Header("Health")]
        [SerializeField, Min(1), Tooltip("Maximum player health in whole HP. The player starts each run at this value with one HUD cell per HP.")]
        private int maximumHealth = 10;

        [Header("Incoming damage")]
        [SerializeField, Min(1), Tooltip("Combat damage units per 1 player HP. Positive fractions of an HP are rounded up.")]
        private int damageUnitsPerHealthPoint = 10;

        public int MaximumHealth => Mathf.Max(1, maximumHealth);
        public int DamageUnitsPerHealthPoint => Mathf.Max(1, damageUnitsPerHealthPoint);
    }
}
