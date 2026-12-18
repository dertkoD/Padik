using System;
using Padik.Health;
using Padik.Player;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Serialization;

namespace Padik.Combat
{
    public enum CombatState { Idle, Charging, Recovery, Blocking, Stunned, BottleCharging }
    public enum AttackOutcome { Hit, Blocked, Missed, Rejected, Dead }

    public readonly struct AttackReport
    {
        public AttackType Type { get; }
        public AttackOutcome Outcome { get; }
        public float AppliedDamage { get; }
        public bool HitEnemy { get; }

        public AttackReport(AttackType type, AttackOutcome outcome, float appliedDamage = 0f, bool hitEnemy = false)
        {
            Type = type;
            Outcome = outcome;
            AppliedDamage = appliedDamage;
            HitEnemy = hitEnemy;
        }
    }

    [DefaultExecutionOrder(20)]
    [DisallowMultipleComponent]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private CombatConfig config;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private MeleeHitDetector hitDetector;
        [SerializeField] private PlayerBlock playerBlock;
        [SerializeField] private PlayerWeapon weapon;
        [FormerlySerializedAs("pipe")]
        [SerializeField] private MeleeWeaponController melee = new();

        private bool combatEnabled = true;
        private bool pendingBlock;
        private PunchHand nextPunchHand = PunchHand.Left;
        private double chargeStarted;
        private double recoveryEnds;
        private double blockStunEnds;
        private double throwInputTime = double.NegativeInfinity;

        public CombatState State { get; private set; }
        public AttackReport? LastAttack { get; private set; }
        public float KickChargeProgress { get; private set; }
        public float BottleChargeProgress { get; private set; }
        public float ChargeProgress => State == CombatState.BottleCharging ? BottleChargeProgress : KickChargeProgress;
        private bool IsBlockStunned => Time.timeAsDouble < blockStunEnds;
        private bool CanFight => isActiveAndEnabled && combatEnabled && !health.IsDead && !IsBlockStunned;

        public event Action<CombatState> OnStateChanged;
        public event Action<AttackType, PunchHand> OnAttackExecuted;
        public event Action<AttackReport> OnAttackResolved;
        public event Action OnCombatReset;
        public int RemainingMeleeCharges => melee.Remaining;
        public bool HasMeleeWeapon => melee.Active;

        public void SetCombatEnabled(bool enabled)
        {
            combatEnabled = enabled;
            if (!enabled)
                CancelActiveInput();
        }

        private void OnEnable()
        {
            input.OnAttackPressed += PressAttack;
            input.OnAttackReleased += ReleaseCharge;
            input.OnBlockChanged += ChangeBlock;
            input.OnCombatInputCancelled += CancelActiveInput;
            health.OnDied += CancelActiveInput;
            playerBlock.OnBlockBroken += BreakBlock;
            weapon.OnEquipmentChanged += ChangeEquipment;
        }

        private void OnDisable()
        {
            input.OnAttackPressed -= PressAttack;
            input.OnAttackReleased -= ReleaseCharge;
            input.OnBlockChanged -= ChangeBlock;
            input.OnCombatInputCancelled -= CancelActiveInput;
            health.OnDied -= CancelActiveInput;
            playerBlock.OnBlockBroken -= BreakBlock;
            weapon.OnEquipmentChanged -= ChangeEquipment;
            CancelActiveInput();
        }

        private void Start() => ResetCombat();

        private void Update()
        {
            if (State == CombatState.Stunned && !IsBlockStunned)
                SetState(CombatState.Idle);

            if (!CanFight)
                return;

            if (State == CombatState.Idle &&
                input.isActiveAndEnabled &&
                MeleeWeaponController.ShortcutPressed)
            {
                melee.ReadShortcut(weapon, ResolveMelee);
            }

            switch (State)
            {
                case CombatState.Charging:
                    UpdateCharge();
                    break;

                case CombatState.BottleCharging:
                    UpdateBottleCharge();
                    break;

                case CombatState.Recovery
                    when !melee.Busy &&
                         Time.timeAsDouble >= recoveryEnds:

                    SetState(pendingBlock
                        ? CombatState.Blocking
                        : CombatState.Idle);

                    break;
            }
        }

        private void PressAttack(double pressedAt)
        {
            if (!CanFight ||
                State != CombatState.Idle ||
                Time.timeAsDouble < recoveryEnds ||
                pressedAt == throwInputTime)
                return;

            if (melee.Active)
            {
                melee.Swing();

                SetState(CombatState.Recovery);

                return;
            }

            chargeStarted = pressedAt;
            SetState(weapon.Equipped != null ? CombatState.BottleCharging : CombatState.Charging);
        }

        private void ResolveMelee(float damage, bool final)
        {
            if (damage > 0f)
                playerBlock.RestoreCharges();

            AttackType type = final
                ? AttackType.MeleeFinisher
                : AttackType.MeleeSweep;

            AttackOutcome outcome = damage > 0f
                ? AttackOutcome.Hit
                : AttackOutcome.Missed;

            Report(new AttackReport(
                type,
                outcome,
                damage,
                damage > 0f));
        }
        
        public bool TryEquipMelee(MeleeWeaponView prefab)
        {
            if (!CanFight || State != CombatState.Idle)
                return false;

            return melee.TryEquip(
                prefab,
                weapon,
                ResolveMelee);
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
                ExecuteAttack(AttackType.Kick);
            else
                KickChargeProgress = Mathf.Clamp01((float)(elapsed / config.KickCharge));
        }

        private void UpdateBottleCharge()
        {
            var equipped = weapon.Equipped;
            if (!input.IsAttackHeld || equipped == null)
            {
                SetState(CombatState.Idle);
                return;
            }

            BottleChargeProgress = CalculateBottleCharge(equipped, InputState.currentTime - chargeStarted);
        }

        private static float CalculateBottleCharge(WeaponConfig equipped, double heldFor) =>
            Mathf.Clamp01((float)((heldFor - equipped.ThrowChargeDelay) / equipped.ThrowChargeDuration));

        private void ReleaseCharge(double releasedAt)
        {
            if (State is not (CombatState.Charging or CombatState.BottleCharging))
                return;

            double heldFor = releasedAt - chargeStarted;
            if (!CanFight || heldFor < 0d)
            {
                SetState(CombatState.Idle);
                return;
            }

            if (State == CombatState.BottleCharging)
            {
                var equipped = weapon.Equipped;
                if (equipped == null)
                    SetState(CombatState.Idle);
                else if (heldFor < equipped.ThrowChargeDelay)
                    ExecuteAttack(AttackType.WeaponMelee, equipped);
                else if (!ThrowBottle(releasedAt, CalculateBottleCharge(equipped, heldFor)))
                    SetState(CombatState.Idle);
                return;
            }

            ExecuteAttack(heldFor >= config.KickCharge ? AttackType.Kick : AttackType.Light);
        }

        private void ExecuteAttack(AttackType type, WeaponConfig equipped = null)
        {
            if (!CanFight || State != (equipped != null ? CombatState.BottleCharging : CombatState.Charging))
                return;

            float recovery = equipped != null ? equipped.MeleeRecovery
                : type == AttackType.Kick ? config.KickRecovery : config.LightRecovery;
            recoveryEnds = Time.timeAsDouble + recovery;
            SetState(CombatState.Recovery);
            if (!CanFight || State != CombatState.Recovery)
            {
                Report(new AttackReport(type, health.IsDead ? AttackOutcome.Dead : AttackOutcome.Rejected));
                return;
            }

            PunchHand punchHand = PunchHand.None;
            if (type == AttackType.Light)
            {
                punchHand = nextPunchHand;
                nextPunchHand = punchHand == PunchHand.Left ? PunchHand.Right : PunchHand.Left;
            }
            OnAttackExecuted?.Invoke(type, punchHand);
            if (!CanFight || State != CombatState.Recovery)
            {
                Report(new AttackReport(type, health.IsDead ? AttackOutcome.Dead : AttackOutcome.Rejected));
                return;
            }

            Vector3 contact = default;
            bool connected = equipped != null
                ? hitDetector.TryWeaponStrike(equipped, out var result, out var successfulEnemyHit, out contact)
                : hitDetector.TryStrike(type, punchHand, out result, out successfulEnemyHit);
            if (equipped != null && successfulEnemyHit)
                weapon.SpendMeleeUse(contact);
            if (equipped == null || (connected && result.Outcome == DamageOutcome.Applied))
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
            Report(new AttackReport(type, outcome, result.AppliedDamage, successfulEnemyHit));
        }

        private void ChangeBlock(bool held, double inputTime)
        {
            if (held && melee.Active && !melee.CanBlock)
                return;

            if (held && weapon.Equipped != null)
            {
                if (CanFight &&
                    State is (CombatState.Idle or CombatState.BottleCharging) &&
                    Time.timeAsDouble >= recoveryEnds)
                    ThrowBottle(inputTime, 0f);

                return;
            }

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

        private bool ThrowBottle(double inputTime, float charge)
        {
            if (!weapon.TryThrow(charge))
                return false;

            throwInputTime = inputTime;
            SetState(CombatState.Idle);
            OnAttackExecuted?.Invoke(AttackType.Projectile, PunchHand.None);
            return true;
        }

        private void ChangeEquipment()
        {
            if (weapon.Equipped == null)
                return;

            pendingBlock = false;
            if (State is CombatState.Charging or CombatState.Blocking)
                SetState(CombatState.Idle);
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

            melee.Close();

            SetState(IsBlockStunned && !health.IsDead
                ? CombatState.Stunned
                : CombatState.Idle);
        }

        private void ResetCombat()
        {
            recoveryEnds = 0;
            LastAttack = null;
            nextPunchHand = PunchHand.Left;
            CancelActiveInput();
            OnCombatReset?.Invoke();
        }

        private void SetState(CombatState state)
        {
            if (state == State)
                return;

            State = state;
            if (state is not (CombatState.Charging or CombatState.BottleCharging))
            {
                chargeStarted = 0d;
                KickChargeProgress = 0f;
                BottleChargeProgress = 0f;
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
