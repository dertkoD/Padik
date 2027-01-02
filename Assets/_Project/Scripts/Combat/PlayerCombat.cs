using System;
using Padik.Health;
using Padik.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Serialization;

namespace Padik.Combat
{
    public enum CombatState { Idle, Charging, Recovery, Blocking, Stunned, WeaponCharging }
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
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [SerializeField] private WeaponConfig debugKnife;
        [SerializeField] private WeaponProjectile[] debugKnifeProjectiles = Array.Empty<WeaponProjectile>();
        private bool bypassKickCooldown;
#endif

        private bool combatEnabled = true;
        private bool pendingBlock;
        private PunchHand nextPunchHand = PunchHand.Left;
        private double chargeStarted;
        private double recoveryEnds;
        private double kickReadyAt;
        private int lastThrowFrame = -1;
        private double blockStunEnds;
        private double throwInputTime = double.NegativeInfinity;

        public CombatState State { get; private set; }
        public AttackReport? LastAttack { get; private set; }
        public float WeaponChargeProgress { get; private set; }
        public float UppercutChargeProgress { get; private set; }
        public float ChargeProgress => State == CombatState.WeaponCharging ? WeaponChargeProgress : UppercutChargeProgress;
        public float KickCooldownProgress => !IsKickCooldownEnabled || config.KickCooldown <= 0f
            ? 1f
            : Mathf.Clamp01(1f - (float)((kickReadyAt - Time.timeAsDouble) / config.KickCooldown));
        private bool IsKickCooldownEnabled
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return !bypassKickCooldown;
#else
                return true;
#endif
            }
        }
        private bool IsBlockStunned => Time.timeAsDouble < blockStunEnds;
        private bool CanFight => isActiveAndEnabled && combatEnabled && !health.IsDead && !IsBlockStunned;

        public event Action<CombatState> OnStateChanged;
        public event Action<AttackType, PunchHand> OnAttackExecuted;
        public event Action<AttackReport> OnAttackResolved;
        public event Action OnCombatReset;
        public event Action OnKickCooldownChanged;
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
            input.OnKickPressed += TryKick;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            input.OnKickCooldownTogglePressed += ToggleKickCooldown;
#endif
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
            input.OnKickPressed -= TryKick;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            input.OnKickCooldownTogglePressed -= ToggleKickCooldown;
#endif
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

            if (State == CombatState.Idle && input.isActiveAndEnabled)
            {
                if (MeleeWeaponController.ShortcutPressed)
                    melee.ReadShortcut(weapon, ResolveMelee);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                else if (Keyboard.current?.mKey.wasPressedThisFrame == true)
                    EquipDebugKnife();
#endif
            }

            switch (State)
            {
                case CombatState.Charging:
                    UpdateCharge();
                    break;

                case CombatState.WeaponCharging:
                    UpdateWeaponCharge();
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
            SetState(weapon.Equipped != null ? CombatState.WeaponCharging : CombatState.Charging);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void ToggleKickCooldown()
        {
            bypassKickCooldown = !bypassKickCooldown;
            OnKickCooldownChanged?.Invoke();
            Debug.Log(bypassKickCooldown ? "Kick cooldown disabled." : "Kick cooldown enabled.", this);
        }

        private void EquipDebugKnife()
        {
            if (debugKnife == null || weapon.Equipped != null || melee.Active || Time.timeScale <= 0f)
                return;

            foreach (var projectile in debugKnifeProjectiles)
            {
                if (weapon.TryEquip(debugKnife, projectile))
                    return;
            }
        }
#endif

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
            if (!input.IsAttackHeld || Time.timeScale <= 0f)
            {
                SetState(CombatState.Idle);
                return;
            }

            double heldFor = InputState.currentTime - chargeStarted;
            UppercutChargeProgress = Mathf.Clamp01((float)(heldFor / config.UppercutChargeDuration));
        }

        private void TryKick(double _)
        {
            if (!CanFight || Time.timeScale <= 0f || lastThrowFrame == Time.frameCount ||
                State is not (CombatState.Idle or CombatState.Charging or CombatState.WeaponCharging))
                return;

            if (!IsKickCooldownEnabled || Time.timeAsDouble >= kickReadyAt)
                ExecuteAttack(AttackType.Kick);
        }

        private void UpdateWeaponCharge()
        {
            var equipped = weapon.Equipped;
            if (!input.IsAttackHeld || equipped == null)
            {
                SetState(CombatState.Idle);
                return;
            }

            WeaponChargeProgress = CalculateWeaponCharge(equipped, InputState.currentTime - chargeStarted);
        }

        private static float CalculateWeaponCharge(WeaponConfig equipped, double heldFor) =>
            Mathf.Clamp01((float)((heldFor - equipped.ThrowChargeDelay) / equipped.ThrowChargeDuration));

        private void ReleaseCharge(double releasedAt)
        {
            if (State is not (CombatState.Charging or CombatState.WeaponCharging))
                return;

            double heldFor = releasedAt - chargeStarted;
            if (!CanFight || heldFor < 0d)
            {
                SetState(CombatState.Idle);
                return;
            }

            if (State == CombatState.WeaponCharging)
            {
                var equipped = weapon.Equipped;
                if (equipped == null)
                    SetState(CombatState.Idle);
                else if (heldFor < equipped.ThrowChargeDelay)
                    ExecuteAttack(equipped.Kind == WeaponKind.Knife ? AttackType.KnifeMelee : AttackType.WeaponMelee, equipped);
                else if (!ThrowWeapon(releasedAt, CalculateWeaponCharge(equipped, heldFor)))
                    SetState(CombatState.Idle);
                return;
            }

            if (heldFor < config.UppercutChargeDuration)
                ExecuteAttack(AttackType.Light);
            else if (Time.timeScale > 0f)
                ExecuteAttack(AttackType.Uppercut);
            else
                SetState(CombatState.Idle);
        }

        private void ExecuteAttack(AttackType type, WeaponConfig equipped = null)
        {
            CombatState startingState = equipped != null ? CombatState.WeaponCharging : CombatState.Charging;
            if (!CanFight || (type != AttackType.Kick && State != startingState))
                return;

            float recovery = equipped != null ? equipped.MeleeRecovery : type switch
            {
                AttackType.Kick => config.KickRecovery,
                AttackType.Uppercut => config.UppercutRecovery,
                _ => config.LightRecovery
            };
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
            if (type == AttackType.Uppercut)
                punchHand = PunchHand.Right;
            if (type == AttackType.Kick)
            {
                kickReadyAt = Time.timeAsDouble + config.KickCooldown;
                OnKickCooldownChanged?.Invoke();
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
            if (held && (melee.CanThrow || weapon.Equipped != null))
            {
                if (CanFight &&
                    State is (CombatState.Idle or CombatState.WeaponCharging) &&
                    Time.timeAsDouble >= recoveryEnds)
                    ThrowWeapon(inputTime, 0f);

                return;
            }

            if (held && melee.Active && !melee.CanBlock)
                return;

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

        private bool ThrowWeapon(double inputTime, float charge)
        {
            AttackType type = weapon.Equipped?.Kind == WeaponKind.Knife ? AttackType.KnifeProjectile : AttackType.Projectile;
            bool launched = melee.Active ? melee.TryThrow() : weapon.TryThrow(charge);
            if (!launched)
                return false;

            throwInputTime = inputTime;
            lastThrowFrame = Time.frameCount;
            SetState(CombatState.Idle);
            OnAttackExecuted?.Invoke(type, PunchHand.None);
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
            kickReadyAt = 0d;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            bypassKickCooldown = false;
#endif
            OnKickCooldownChanged?.Invoke();
            lastThrowFrame = -1;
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
            if (state is not (CombatState.Charging or CombatState.WeaponCharging))
            {
                chargeStarted = 0d;
                WeaponChargeProgress = 0f;
                UppercutChargeProgress = 0f;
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
