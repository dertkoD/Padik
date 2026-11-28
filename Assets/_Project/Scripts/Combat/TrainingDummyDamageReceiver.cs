using System;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class TrainingDummyDamageReceiver : MonoBehaviour, IDamageable
    {
        [SerializeField] private EnemyHealth health;
        [SerializeField] private CombatConfig config;
        [SerializeField] private Transform facing;
        [SerializeField] private bool blocksFrontalAttacks;

        public bool CanReceiveDamage => isActiveAndEnabled && health.CanReceiveDamage;
        public event Action<DamageResult> OnHitResolved;

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid)
                return DamageResult.Rejected;

            DamageResult result = blocksFrontalAttacks && BlockDirection.CanBlock(facing, damage, config.FrontalBlockAngle)
                ? DamageResult.Blocked
                : health.ReceiveDamage(damage);
            OnHitResolved?.Invoke(result);
            return result;
        }
    }
}
