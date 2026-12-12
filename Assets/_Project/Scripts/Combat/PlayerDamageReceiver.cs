using System;
using Padik.Health;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerDamageReceiver : MonoBehaviour, IDamageable
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerBlock playerBlock;

        public bool CanReceiveDamage => isActiveAndEnabled && !health.IsDead;
        public event Action<DamageInfo, DamageResult> OnDamageReceived;

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid)
                return DamageResult.Rejected;

            DamageResult result = playerBlock.TryBlock(damage)
                ? DamageResult.Blocked
                : DamageResult.Applied(health.TakeDamage(damage.Amount));

            OnDamageReceived?.Invoke(damage, result);
            return result;
        }
    }
}
