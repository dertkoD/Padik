using System;
using Padik.Health;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField, Tooltip("The player's combat component used to equip melee weapon pickups.")]
        private PlayerCombat combat;
        [SerializeField] private Transform aimPivot;
        [SerializeField] private DamageableRegistry damageables;

        private WeaponProjectile projectile;
        internal bool MeleeInHands { get; set; }

        public WeaponConfig Equipped { get; private set; }
        public int RemainingMeleeUses { get; private set; }
        public Collider Body => health.Body;
        public event Action OnEquipmentChanged;

        internal bool TryEquipMelee(MeleeWeaponView prefab) =>
            combat != null && combat.TryEquipMelee(prefab);

        internal bool TryEquip(WeaponConfig config, WeaponProjectile throwable)
        {
            if (!isActiveAndEnabled || health.IsDead || MeleeInHands || Equipped != null || config == null)
                return false;
            if (throwable == null || throwable.gameObject.activeSelf)
                return false;

            projectile = throwable;
            Equipped = config;
            RemainingMeleeUses = config.MaximumMeleeUses;
            OnEquipmentChanged?.Invoke();
            return true;
        }

        internal void SpendMeleeUse(Vector3 contact)
        {
            if (Equipped != null && --RemainingMeleeUses <= 0)
            {
                projectile?.PlayShatter(contact);
                Clear();
            }
        }

        internal bool TryThrow(float charge)
        {
            if (Equipped == null || health.IsDead || projectile == null)
                return false;

            Vector3 origin = aimPivot.position;
            Vector3 direction = aimPivot.forward;
            var thrown = projectile;
            var config = Equipped;
            Clear();
            thrown.Launch(origin, direction, Body, damageables, config, charge);
            return true;
        }

        private void Clear()
        {
            Equipped = null;
            projectile = null;
            RemainingMeleeUses = 0;
            OnEquipmentChanged?.Invoke();
        }
    }
}
