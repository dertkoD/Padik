using System;
using Padik.Health;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private DamageableRegistry damageables;

        private BottleProjectile projectile;

        public WeaponConfig Equipped { get; private set; }
        public int RemainingMeleeUses { get; private set; }
        public Collider Body => health.Body;
        public event Action OnEquipmentChanged;

        internal bool TryEquip(WeaponConfig config, BottleProjectile throwable)
        {
            if (!isActiveAndEnabled || health.IsDead || Equipped != null || config == null || throwable == null)
                return false;

            projectile = throwable;
            Equipped = config;
            RemainingMeleeUses = config.MaximumMeleeUses;
            OnEquipmentChanged?.Invoke();
            return true;
        }

        internal void SpendMeleeUse()
        {
            if (Equipped != null && --RemainingMeleeUses <= 0)
                Clear();
        }

        internal bool TryThrow()
        {
            if (Equipped == null || health.IsDead || projectile == null)
                return false;

            var aim = aimCamera.transform;
            var thrown = projectile;
            var config = Equipped;
            Clear();
            thrown.Launch(aim.position, aim.forward, Body, damageables, config);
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
