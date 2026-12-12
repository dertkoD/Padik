using System;
using Padik.Health;
using Padik.Player;
using UnityEngine;
using Padik.Inventory;

namespace Padik.Combat
{
    public enum CombatState { Idle, Charging, Recovery, Blocking }
    public enum AttackOutcome { Hit, Blocked, Missed, Rejected, Dead }

    public readonly struct AttackReport
    {
        public AttackType Type { get; }
        public AttackOutcome Outcome { get; }
        public float AppliedDamage { get; }

        public AttackReport(AttackType type, AttackOutcome outcome, float appliedDamage = 0f)
        {
            Type = type;
            Outcome = outcome;
            AppliedDamage = appliedDamage;
        }
    }

    [DisallowMultipleComponent]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private CombatConfig config;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private MeleeHitDetector hitDetector;
        [SerializeField] private PlayerBlock playerBlock;
        [SerializeField] private PlayerBottleThrower bottleThrower;

        private bool combatEnabled = true;
        private bool pendingBlock;
        private double chargeStarted;
        private double recoveryEnds;

        public CombatState State { get; private set; }
        public float ChargeProgress { get; private set; }
        public AttackReport? LastAttack { get; private set; }
        private bool CanFight => isActiveAndEnabled && combatEnabled && !health.IsDead;

        public event Action<CombatState> OnStateChanged;
        public event Action OnAttackChargeStarted;
        public event Action<float> OnChargeProgress;
        public event Action OnHeavyAttackReady;
        public event Action<AttackType> OnAttackExecuted;
        public event Action<AttackReport> OnAttackResolved;
        public event Action OnCombatReset;

        public void SetCombatEnabled(bool enabled)
        {
            combatEnabled = enabled;
            if (!enabled)
                CancelActiveInput();
        }

        private void OnEnable()
        {
            input.OnAttackPressed += BeginCharge;
            input.OnAttackReleased += ReleaseCharge;
            input.OnBlockChanged += ChangeBlock;
            input.OnCombatInputCancelled += CancelActiveInput;
            health.OnDied += CancelActiveInput;
        }

        private void OnDisable()
        {
            input.OnAttackPressed -= BeginCharge;
            input.OnAttackReleased -= ReleaseCharge;
            input.OnBlockChanged -= ChangeBlock;
            input.OnCombatInputCancelled -= CancelActiveInput;
            health.OnDied -= CancelActiveInput;
            CancelActiveInput();
        }

        private void Start() => ResetCombat();

        private void Update()
        {
            if (!CanFight)
                return;

            switch (State)
            {
                case CombatState.Charging:
                    UpdateCharge();
                    break;
                case CombatState.Recovery when Time.timeAsDouble >= recoveryEnds:
                    SetState(pendingBlock ? CombatState.Blocking : CombatState.Idle);
                    break;
            }
        }

        private void BeginCharge()
        {
            if (!CanFight || State != CombatState.Idle || Time.timeAsDouble < recoveryEnds)
                return;

            if (bottleThrower != null && bottleThrower.TryThrow())
                return;

            chargeStarted = Time.timeAsDouble;
            ChargeProgress = 0f;
            SetState(CombatState.Charging);
            OnAttackChargeStarted?.Invoke();
        }

        private void UpdateCharge()
        {
            float fraction = Mathf.Clamp01((float)(Time.timeAsDouble - chargeStarted) / config.HeavyCharge);
            if (fraction == ChargeProgress)
                return;

            ChargeProgress = fraction;
            OnChargeProgress?.Invoke(fraction);
            if (fraction == 1f)
                OnHeavyAttackReady?.Invoke();
        }

        private void ReleaseCharge()
        {
            if (!CanFight || State != CombatState.Charging)
                return;

            UpdateCharge();
            if (!CanFight || State != CombatState.Charging)
                return;

            bool heavy = ChargeProgress >= 1f;
            var type = heavy ? AttackType.Heavy : AttackType.Light;
            recoveryEnds = Time.timeAsDouble + (heavy ? config.HeavyRecovery : config.LightRecovery);
            SetState(CombatState.Recovery);
            if (!CanFight || State != CombatState.Recovery)
            {
                Report(new AttackReport(type, health.IsDead ? AttackOutcome.Dead : AttackOutcome.Rejected));
                return;
            }

            OnAttackExecuted?.Invoke(type);
            if (!CanFight || State != CombatState.Recovery)
            {
                Report(new AttackReport(type, health.IsDead ? AttackOutcome.Dead : AttackOutcome.Rejected));
                return;
            }

            if (!hitDetector.TryStrike(type, heavy ? config.HeavyDamage : config.LightDamage, heavy, out var result))
            {
                Report(new AttackReport(type, AttackOutcome.Missed));
                return;
            }

            var outcome = result.Outcome switch
            {
                DamageOutcome.Applied => AttackOutcome.Hit,
                DamageOutcome.Blocked => AttackOutcome.Blocked,
                _ => AttackOutcome.Rejected
            };
            Report(new AttackReport(type, outcome, result.AppliedDamage));
        }

        private void ChangeBlock(bool held)
        {
            pendingBlock = held && CanFight;
            if (!pendingBlock)
            {
                if (State == CombatState.Blocking)
                    SetState(CombatState.Idle);
                return;
            }

            if (State != CombatState.Recovery)
                SetState(CombatState.Blocking);
        }

        private void CancelActiveInput()
        {
            pendingBlock = false;
            ChargeProgress = 0f;
            SetState(CombatState.Idle);
        }

        private void ResetCombat()
        {
            recoveryEnds = 0;
            LastAttack = null;
            CancelActiveInput();
            OnCombatReset?.Invoke();
        }

        private void SetState(CombatState state)
        {
            if (state == State)
                return;

            State = state;
            if (state != CombatState.Charging)
                ChargeProgress = 0f;
            playerBlock.SetBlocking(state == CombatState.Blocking);
            OnStateChanged?.Invoke(state);
        }

        private void Report(AttackReport report)
        {
            LastAttack = report;
            OnAttackResolved?.Invoke(report);
        }
    }
}
