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

        [Header("Melee Weapon")]
        [SerializeField] private MeleeWeaponView meleeWeaponPrefab;

        private bool collected;

        private void OnTriggerEnter(Collider other)
        {
            if (collected || player == null || other != player.Body)
                return;

            collected = true;

            if (!TryEquip())
            {
                collected = false;
                return;
            }

            pickupTrigger.enabled = false;
            groundVisual.SetActive(false);
        }

        private bool TryEquip()
        {
            if (meleeWeaponPrefab != null)
            {
                if (!player.TryGetComponent<PlayerCombat>(out var combat))
                    return false;

                return combat.TryEquipMelee(meleeWeaponPrefab);
            }

            return player.TryEquip(config, projectile);
        }
    }
}