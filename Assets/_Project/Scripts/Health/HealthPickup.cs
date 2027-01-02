using Padik.Interaction;
using UnityEngine;

namespace Padik.Health
{
    [DisallowMultipleComponent]
    public sealed class HealthPickup : MonoBehaviour
    {
        [SerializeField] private HealthPickupConfig config;
        [SerializeField] private PlayerHealth player;
        [SerializeField, Tooltip("Ground sprite and trigger multipliers applied once on spawn.")]
        private PickupVisualConfig presentation;
        [SerializeField, Tooltip("Only the billboard child is lifted and scaled.")]
        private Transform groundVisual;
        [SerializeField, Tooltip("Contact trigger with the authored size and local center.")]
        private BoxCollider pickupTrigger;

        private bool consumed;

        private void Awake() => presentation.Apply(groundVisual, pickupTrigger, isHealth: true);

        private void OnTriggerEnter(Collider other)
        {
            if (consumed || player == null || other != player.Body || player.IsDead ||
                player.CurrentHealth >= player.MaxHealth || !PickupAccess.HasClearPath(other, groundVisual))
                return;

            if (player.Restore(config.RestoreAmount) == 0)
                return;

            consumed = true;
            gameObject.SetActive(false);
        }
    }
}
