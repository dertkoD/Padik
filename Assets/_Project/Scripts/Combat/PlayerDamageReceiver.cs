using System;
using Padik.Energy;
using Padik.Safezones;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerDamageReceiver : MonoBehaviour, IDamageable
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private PlayerBlock playerBlock;
        [SerializeField] private PlayerSafezone safezone;

        public bool CanReceiveDamage => isActiveAndEnabled && !energy.IsDepleted
            && (safezone == null || !safezone.IsEnemyProtected);
        public event Action<DamageInfo, DamageResult> OnDamageReceived;

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid)
                return DamageResult.Rejected;

            DamageResult result = DamageResult.Blocked;
            if (!playerBlock.Blocks(damage))
            {
                float before = energy.CurrentEnergy;
                energy.TakeDamage(damage.Amount);
                result = DamageResult.Applied(before - energy.CurrentEnergy);
            }

            OnDamageReceived?.Invoke(damage, result);
            return result;
        }
    }
}
