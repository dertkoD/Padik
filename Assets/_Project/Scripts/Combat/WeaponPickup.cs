using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class WeaponPickup : MonoBehaviour
    {
        [SerializeField] private WeaponConfig config;
        [SerializeField] private PlayerWeapon player;
        [SerializeField] private Collider pickupTrigger;
        [SerializeField] private GameObject groundVisual;
        [SerializeField] private BottleProjectile projectile;

        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected || player == null || other != player.Body)
                return;

            collected = true;
            if (!player.TryEquip(config, projectile))
            {
                collected = false;
                return;
            }

            pickupTrigger.enabled = false;
            groundVisual.SetActive(false);
        }
    }
}
