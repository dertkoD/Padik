using System;
using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class PlayerEnergy : MonoBehaviour
    {
        private const float DefaultMaxEnergy = 100f;

        [SerializeField, Min(0.01f)] private float maxEnergy = DefaultMaxEnergy;
        [SerializeField, Min(0f)] private float startingEnergy = DefaultMaxEnergy;

        public float CurrentEnergy { get; private set; }
        public float MaxEnergy { get; private set; } = DefaultMaxEnergy;
        public float NormalizedEnergy => CurrentEnergy / MaxEnergy;
        public bool IsDepleted => CurrentEnergy <= 0f;

        public event Action<float, float> OnEnergyChanged;
        public event Action OnEnergyDepleted;
        public event Action OnRunStarted;

        private void Awake()
        {
            BeginNewRun();
        }

        public void BeginNewRun()
        {
            MaxEnergy = float.IsFinite(maxEnergy) && maxEnergy > 0f ? maxEnergy : DefaultMaxEnergy;
            float initialEnergy = float.IsFinite(startingEnergy)
                ? Mathf.Clamp(startingEnergy, 0f, MaxEnergy)
                : MaxEnergy;
            bool changed = CurrentEnergy != initialEnergy;
            CurrentEnergy = initialEnergy;

            OnRunStarted?.Invoke();
            if (changed)
                OnEnergyChanged?.Invoke(initialEnergy, MaxEnergy);
            if (initialEnergy == 0f)
                OnEnergyDepleted?.Invoke();
        }

        public bool HasEnough(float amount)
        {
            return !IsDepleted && IsValidAmount(amount) && amount <= CurrentEnergy;
        }

        public bool TrySpend(float amount)
        {
            if (!HasEnough(amount))
                return false;

            SetEnergy(CurrentEnergy - amount);
            return true;
        }

        public void Drain(float amount)
        {
            if (!IsDepleted && IsValidAmount(amount))
                SetEnergy(Mathf.Max(0f, CurrentEnergy - amount));
        }

        public void TakeDamage(float amount)
        {
            Drain(amount);
        }

        public void Restore(float amount)
        {
            if (!IsDepleted && IsValidAmount(amount))
                SetEnergy(Mathf.Min(MaxEnergy, CurrentEnergy + amount));
        }

        private static bool IsValidAmount(float amount)
        {
            return float.IsFinite(amount) && amount >= 0f;
        }

        private void SetEnergy(float value)
        {
            if (CurrentEnergy == value)
                return;

            CurrentEnergy = value;
            OnEnergyChanged?.Invoke(value, MaxEnergy);
            if (value == 0f)
                OnEnergyDepleted?.Invoke();
        }
    }
}
