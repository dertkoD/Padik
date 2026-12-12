using UnityEngine;

namespace Padik.Health
{
    [DisallowMultipleComponent]
    public sealed class HealthPickup : MonoBehaviour
    {
        [SerializeField] private HealthPickupConfig config;
        [SerializeField] private PlayerHealth player;

        private bool consumed;

        private void OnTriggerEnter(Collider other)
        {
            if (consumed || player == null || other != player.Body)
                return;

            if (player.Restore(config.RestoreAmount) == 0)
                return;

            consumed = true;
            gameObject.SetActive(false);
        }
    }
}
