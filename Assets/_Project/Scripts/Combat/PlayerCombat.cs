using System;
using Padik.Health;
using Padik.Player;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using Padik.Inventory;

namespace Padik.Combat
{
    public enum CombatState { Idle, Charging, Recovery, Blocking, Stunned }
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
        private double blockStunEnds;

        public CombatState State { get; private set; }
        public float ChargeProgress { get; private set; }
        public AttackReport? LastAttack { get; private set; }
        private bool IsBlockStunned => Time.timeAsDouble < blockStunEnds;
        private bool CanFight => isActiveAndEnabled && combatEnabled && !health.IsDead && !IsBlockStunned;

        public event Action<CombatState> OnStateChanged;
        public event Action OnAttackChargeStarted;
        public event Action<float> OnChargeProgress;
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
            playerBlock.OnBlockBroken += BreakBlock;
        }

        private void OnDisable()
        {
            input.OnAttackPressed -= BeginCharge;
            input.OnAttackReleased -= ReleaseCharge;
            input.OnBlockChanged -= ChangeBlock;
            input.OnCombatInputCancelled -= CancelActiveInput;
            health.OnDied -= CancelActiveInput;
            playerBlock.OnBlockBroken -= BreakBlock;
            CancelActiveInput();
        }

        private void Start() => ResetCombat();

        private void Update()
        {
            if (State == CombatState.Stunned && !IsBlockStunned)
                SetState(CombatState.Idle);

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

        private void BeginCharge(double pressedAt)
        {
            if (!CanFight || State != CombatState.Idle || Time.timeAsDouble < recoveryEnds)
                return;

            if (bottleThrower != null && bottleThrower.TryThrow())
                return;

            chargeStarted = pressedAt;
            ChargeProgress = 0f;
            SetState(CombatState.Charging);
            OnAttackChargeStarted?.Invoke();
        }

        private void UpdateCharge()
        {
            if (!input.IsAttackHeld)
            {
                SetState(CombatState.Idle);
                return;
            }

            double elapsed = InputState.currentTime - chargeStarted;
            if (elapsed >= config.KickCharge)
            {
                ExecuteAttack(AttackType.Kick);
                return;
            }

            float fraction = Mathf.Clamp01((float)(elapsed / config.KickCharge));
            if (fraction == ChargeProgress)
                return;

            ChargeProgress = fraction;
            OnChargeProgress?.Invoke(fraction);
        }

        private void ReleaseCharge(double releasedAt)
        {
            if (State != CombatState.Charging)
                return;

            double heldFor = releasedAt - chargeStarted;
            if (!CanFight || heldFor < 0d)
            {
                SetState(CombatState.Idle);
                return;
            }

            ExecuteAttack(heldFor >= config.KickCharge ? AttackType.Kick : AttackType.Light);
        }

        private void ExecuteAttack(AttackType type)
        {
            if (!CanFight || State != CombatState.Charging)
                return;

            recoveryEnds = Time.timeAsDouble + (type == AttackType.Kick ? config.KickRecovery : config.LightRecovery);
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

            bool connected = hitDetector.TryStrike(type, out var result);
            playerBlock.RestoreCharges();
            if (!connected)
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

        private void BreakBlock()
        {
            pendingBlock = false;
            blockStunEnds = Time.timeAsDouble + config.BlockBreakStunDuration;
            SetState(CombatState.Stunned);
        }

        private void CancelActiveInput()
        {
            pendingBlock = false;
            ChargeProgress = 0f;
            SetState(IsBlockStunned && !health.IsDead ? CombatState.Stunned : CombatState.Idle);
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
            {
                chargeStarted = 0d;
                ChargeProgress = 0f;
            }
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
