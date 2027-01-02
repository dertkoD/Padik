using System;
using UnityEngine;

namespace Padik.Health
{
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerHealthConfig config;
        [SerializeField] private CharacterController body;

        public CharacterController Body => body;
        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; private set; }
        public bool IsDead => CurrentHealth == 0;

        public event Action<int, int> OnHealthChanged;
        public event Action OnHealthLost;
        public event Action OnHealthRestored;
        public event Action OnDied;

        private void Awake()
        {
            MaxHealth = config.MaximumHealth;
            CurrentHealth = MaxHealth;
        }

        public int TakeDamage(float damageUnits)
        {
            if (IsDead || !float.IsFinite(damageUnits) || damageUnits <= 0f)
                return 0;

            double cells = Math.Ceiling((double)damageUnits / config.DamageUnitsPerHealthPoint);
            int removed = (int)Math.Min(cells, CurrentHealth);
            CurrentHealth -= removed;
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            OnHealthLost?.Invoke();

            if (IsDead)
                OnDied?.Invoke();

            return removed;
        }

        public int Restore(int amount)
        {
            if (IsDead || amount <= 0)
                return 0;

            int restored = Math.Min(amount, MaxHealth - CurrentHealth);
            if (restored == 0)
                return 0;

            CurrentHealth += restored;
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            OnHealthRestored?.Invoke();
            return restored;
        }
    }
}
