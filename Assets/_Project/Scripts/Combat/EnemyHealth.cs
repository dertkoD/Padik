using System;
using Padik.Enemies;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class EnemyHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(0.01f)] private float maxHealth = 30f;
        [SerializeField] private EnemyConfig config;
        [SerializeField] private EnemyBleeding bleeding;

        public float CurrentHealth { get; private set; }
        public float MaxHealth { get; private set; } = 30f;
        public bool IsDefeated => CurrentHealth <= 0f;
        public bool CanReceiveDamage => isActiveAndEnabled && !IsDefeated;

        public event Action<float, float> OnHealthChanged;
        public event Action OnDefeated;
        internal static event Action<EnemyHealth> OnAnyDefeated;
        public event Action OnHealthReset;
        public event Action<DamageInfo> OnDamageApplied;
        
        public event Action<float, Vector3, float> OnControlApplied;
        internal event Action<Vector3, CombatConfig, DamageableRegistry> OnKicked;
        internal event Action<CombatConfig> OnUppercut;

        private void Awake() => ResetHealth();

        public void ResetHealth()
        {
            float configuredHealth = config != null ? config.MaxHealth : maxHealth;
            MaxHealth = float.IsFinite(configuredHealth) && configuredHealth > 0f ? configuredHealth : 30f;
            SetHealth(MaxHealth);
            OnHealthReset?.Invoke();
        }

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid)
                return DamageResult.Rejected;

            float remaining = Mathf.Max(0f, CurrentHealth - damage.Amount);
            float applied = CurrentHealth - remaining;
            if (applied <= 0f)
                return DamageResult.Rejected;

            SetHealth(remaining);
            OnDamageApplied?.Invoke(damage);
            if (remaining == 0f)
            {
                OnDefeated?.Invoke();
                OnAnyDefeated?.Invoke(this);
            }
            else if (damage.Bleeding != null && damage.AttackType != AttackType.BleedTick && bleeding != null)
                bleeding.Apply(damage.Bleeding, damage.HitPosition);
            return DamageResult.Applied(applied);
        }

        private void SetHealth(float value)
        {
            if (CurrentHealth == value)
                return;

            CurrentHealth = value;
            OnHealthChanged?.Invoke(value, MaxHealth);
        }
        
        internal void ApplyKickKnockback(Vector3 direction, CombatConfig kickConfig, DamageableRegistry damageables)
        {
            if (CanReceiveDamage)
                OnKicked?.Invoke(direction, kickConfig, damageables);
        }

        internal void ApplyUppercutLaunch(CombatConfig settings)
        {
            if (CanReceiveDamage)
                OnUppercut?.Invoke(settings);
        }

        public void ApplyControl(float stunDuration, Vector3 pushDirection, float pushSpeed)
        {
            if (CanReceiveDamage)
                OnControlApplied?.Invoke(stunDuration, pushDirection, pushSpeed);
        }
    }
}
