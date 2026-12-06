using System;
using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class EnergyAutoDrain : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private EnergyAutoDrainConfig config;

        private bool enabledForRun;
        private double remaining;

        public float DrainAmount { get; private set; }
        public float DrainInterval { get; private set; }
        public bool IsAutoDrainEnabled => isActiveAndEnabled && enabledForRun && DrainAmount > 0f && !energy.IsDepleted;
        public float SecondsUntilNextDrain => IsAutoDrainEnabled ? (float)Math.Max(0d, remaining) : 0f;

        private void OnEnable()
        {
            energy.OnRunStarted += ResetRun;
            ResetRun();
        }

        private void OnDisable() => energy.OnRunStarted -= ResetRun;

        /// <summary>Changes the drain for the current run. Resuming starts a fresh interval.</summary>
        public void SetAutoDrainEnabled(bool enabled)
        {
            if (enabledForRun == enabled)
                return;

            enabledForRun = enabled;
            remaining = DrainInterval;
        }

        private void ResetRun()
        {
            DrainAmount = config.DrainAmount;
            DrainInterval = config.DrainInterval;
            enabledForRun = config.EnabledAtRunStart;
            remaining = DrainInterval;
        }

        private void Update()
        {
            if (!IsAutoDrainEnabled || Time.timeScale == 0f)
                return;

            remaining -= Time.deltaTime;
            if (remaining > 0d)
                return;

            double ticks = 1d + Math.Floor(-remaining / DrainInterval);
            remaining += ticks * DrainInterval;
            energy.Drain((float)Math.Min(energy.CurrentEnergy, ticks * DrainAmount));
        }
    }
}
