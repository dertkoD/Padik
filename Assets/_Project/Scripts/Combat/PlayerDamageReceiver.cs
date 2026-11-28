using System;
using Padik.Energy;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerDamageReceiver : MonoBehaviour, IDamageable
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private PlayerBlock playerBlock;

        public bool CanReceiveDamage => isActiveAndEnabled && !energy.IsDepleted;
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
