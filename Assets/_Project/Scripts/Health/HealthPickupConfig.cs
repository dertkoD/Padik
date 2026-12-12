using UnityEngine;

namespace Padik.Health
{
    [CreateAssetMenu(menuName = "Padik/Health/Health Pickup Config")]
    public sealed class HealthPickupConfig : ScriptableObject
    {
        [SerializeField, Min(1), Tooltip("Whole HP restored on contact. A pickup stays available if no health is restored.")]
        private int restoreAmount = 1;

        public int RestoreAmount => Mathf.Max(1, restoreAmount);
    }
}
