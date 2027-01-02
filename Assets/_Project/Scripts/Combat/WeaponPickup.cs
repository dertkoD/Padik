using System;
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
        [SerializeField] private WeaponProjectile projectile;
        [SerializeField, Tooltip("Optional inactive projectiles of the same weapon type for repeat pickups while a previous throw is in flight.")]
        private WeaponProjectile[] reserveProjectiles = Array.Empty<WeaponProjectile>();

        [Header("Melee Weapon")]
        [SerializeField] private MeleeWeaponView meleeWeaponPrefab;

        public bool IsCollected { get; private set; }
        public event Action OnCollected;

        private void OnTriggerEnter(Collider other)
        {
            if (IsCollected || player == null || other != player.Body)
                return;

            IsCollected = true;

            if (!TryEquip())
            {
                IsCollected = false;
                return;
            }

            pickupTrigger.enabled = false;
            groundVisual.SetActive(false);
            OnCollected?.Invoke();
        }

        public void Rearm()
        {
            if (!IsCollected)
                return;

            IsCollected = false;
            groundVisual.SetActive(true);
            pickupTrigger.enabled = true;
        }

        private bool TryEquip()
        {
            if (meleeWeaponPrefab != null)
                return player.TryEquipMelee(meleeWeaponPrefab);

            if (projectile != null && !projectile.gameObject.activeSelf)
                return player.TryEquip(config, projectile);

            foreach (var reserve in reserveProjectiles)
                if (reserve != null && !reserve.gameObject.activeSelf)
                    return player.TryEquip(config, reserve);

            return false;
        }
    }
}
