using System;
using System.Collections.Generic;
using Padik.Combat;
using UnityEngine;

namespace Padik.Enemies
{
    public enum EnemyState
    {
        Idle, Alert, Chase, AttackWindup, Attack, Recovery, HitReaction, ReturnToSpawn, Defeated, WaitingForAttack, Stunned,
        AttackLunge
    }

    [DisallowMultipleComponent]
    public sealed class EnemyStateMachine : MonoBehaviour
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private EnemyHealth health;
        [SerializeField] private EnemyMovement movement;
        [SerializeField] private EnemyDetection detection;
        [SerializeField] private EnemyAttack attack;
        [SerializeField] private DamageableRegistration registration;
        [SerializeField] private EnemyTarget target;
        [SerializeField] private bool automaticAggression = true;

        internal static readonly HashSet<EnemyStateMachine> ActiveEngagements = new();
        internal static event Action<EnemyStateMachine> OnEngagementChanged;

        private Transform root;
        internal EnemyTarget EngagedTarget { get; private set; }
        private double phaseEnds;
        private double recoveryEnds;
        private double nextHitReaction;
        private bool autonomousCombat = true;
        private bool attackIncapacitated;
        private bool wantsAttackSlot;
        private Vector3 committedDirection;
        private Vector3 lungeDestination;
        private float lungeTimeLeft;
        private float lungeSpeed;
        private double stunEnds;
        private bool resumeCombatAfterStun;
        private Vector3 waitingOrbitPoint;
        private bool hasWaitingOrbitPoint;
        private double nextWaitingOrbit;
        private double waitingOrbitDeadline;

        public EnemyState State { get; private set; }
        public bool IsAutomaticAggressionEnabled => automaticAggression;
        public bool IsAutonomousCombatEnabled => autonomousCombat;
        public bool IsAlive => isActiveAndEnabled && !health.IsDefeated;
        public EnemyGroup Group { get; private set; }
        public bool HasAttackSlot { get; private set; }
        public bool IsHostile { get; private set; }
        internal EnemyMovement Movement => movement;
        internal bool CanHoldAttackSlot => wantsAttackSlot && IsAlive && autonomousCombat && !attackIncapacitated && !movement.HasForcedMovement && State != EnemyState.Stunned
            && target != null && target.IsAvailable;
        public float TargetDistance => root != null && target != null && target.Identity != null && target.IsAvailable
            ? Vector3.Distance(root.position, target.GroundPosition) : 0f;
        public event Action<EnemyState> OnStateChanged;
        public event Action OnPerceptionSampled;
        public event Action<DamageResult> OnAttackResolved;
        public event Action OnAttackSlotChanged;

        private void Awake() => root = transform;

        private void OnEnable()
        {
            health.OnDamageApplied += ReactToDamage;
            health.OnDefeated += Defeat;
            health.OnHealthReset += ResetAfterDefeat;
            health.OnControlApplied += ApplyControl;
            health.OnKicked += BeginKickKnockback;
            health.OnUppercut += BeginUppercutLaunch;
            Group?.RefreshAttackSlots();
            RefreshEngagement();
        }

        private void OnDisable()
        {
            health.OnDamageApplied -= ReactToDamage;
            health.OnDefeated -= Defeat;
            health.OnHealthReset -= ResetAfterDefeat;
            health.OnControlApplied -= ApplyControl;
            health.OnKicked -= BeginKickKnockback;
            health.OnUppercut -= BeginUppercutLaunch;
            movement.CancelForcedMovement();
            if (Group != null)
            {
                RequestAttackSlot(false);
                if (State is not (EnemyState.Idle or EnemyState.Defeated or EnemyState.Stunned))
                    ChangeState(EnemyState.ReturnToSpawn, Time.timeAsDouble);
            }
            RefreshEngagement();
        }

        public void SetAutomaticAggression(bool enabled) => automaticAggression = enabled;

        public void SetAutonomousCombatEnabled(bool enabled)
        {
            autonomousCombat = enabled;
            if (!enabled && State is not (EnemyState.Idle or EnemyState.Defeated or EnemyState.Stunned))
            {
                ChangeState(EnemyState.ReturnToSpawn, Time.timeAsDouble);
            }
            RefreshEngagement();
        }

        public void SetHostile(EnemyTarget newTarget)
        {
            if (!autonomousCombat || health.IsDefeated || newTarget == null || !newTarget.IsAvailable)
                return;

            MakeHostile(newTarget);
            Group?.AlertAllies(this, newTarget);
        }

        public void SetAttackIncapacitated(bool incapacitated)
        {
            if (attackIncapacitated == incapacitated)
                return;

            attackIncapacitated = incapacitated;
            if (incapacitated && State is not (EnemyState.Idle or EnemyState.ReturnToSpawn or EnemyState.Defeated or EnemyState.Stunned))
                ChangeState(EnemyState.HitReaction, Time.timeAsDouble);
            RefreshEngagement();
        }

        internal bool TryJoinGroup(EnemyGroup group)
        {
            if (Group != null)
                return false;

            Group = group;
            movement.SetGroup(group);
            OnAttackSlotChanged?.Invoke();
            return true;
        }

        internal void AcceptGroupAlert(EnemyTarget newTarget)
        {
            if (autonomousCombat)
                MakeHostile(newTarget);
        }

        internal void SetAttackSlot(bool assigned)
        {
            if (HasAttackSlot == assigned)
                return;

            HasAttackSlot = assigned;
            OnAttackSlotChanged?.Invoke();
        }

        private void MakeHostile(EnemyTarget newTarget)
        {
            IsHostile = true;

            if (State == EnemyState.Stunned)
            {
                target = newTarget;
                resumeCombatAfterStun = true;
                RefreshEngagement();
                return;
            }

            if (target == newTarget && State != EnemyState.Idle && State != EnemyState.ReturnToSpawn)
                return;

            target = newTarget;
            detection.Clear();
            if (!attackIncapacitated)
                ChangeState(EnemyState.Alert, Time.timeAsDouble);
            RefreshEngagement();
        }

        private void Update()
        {
            if (State == EnemyState.Defeated)
                return;

            if (movement.HasForcedMovement)
            {
                movement.Step(Time.deltaTime);
                return;
            }

            double now = Time.timeAsDouble;
            bool canEngage = autonomousCombat && target != null && target.IsAvailable;
            if (State == EnemyState.Stunned)
            {
                movement.Step(Time.deltaTime);
                if (now >= stunEnds)
                {
                    ChangeState(canEngage && resumeCombatAfterStun
                        ? EnemyState.Alert
                        : EnemyState.ReturnToSpawn, now);
                }

                return;
            }
            if (attackIncapacitated)
            {
                movement.Step(Time.deltaTime);
                return;
            }

            if (!canEngage && State != EnemyState.Idle && State != EnemyState.ReturnToSpawn)
                ChangeState(EnemyState.ReturnToSpawn, now);

            Vector3 ground = canEngage ? target.GroundPosition : default;
            if (Group != null && IsAttackingState(State) && !HasAttackSlot)
                ChangeState(EnemyState.WaitingForAttack, now);

            switch (State)
            {
                case EnemyState.Idle:
                    if (canEngage)
                    {
                        if (IsHostile)
                        {
                            ChangeState(EnemyState.Alert, now);
                        }
                        else if (automaticAggression && Sample(now, true) && detection.IsVisible)
                        {
                            IsHostile = true;
                            ChangeState(EnemyState.Alert, now);
                            Group?.AlertAllies(this, target);
                        }
                    }
                    movement.Step(Time.deltaTime);
                    break;
                case EnemyState.Alert:
                    movement.Face(ground);
                    movement.Step(Time.deltaTime);
                    if (now >= phaseEnds)
                        ResumePursuit(now, ground);
                    break;
                case EnemyState.Chase:
                    Chase(now, ground);
                    break;
                case EnemyState.WaitingForAttack:
                    WaitForAttack(now, ground);
                    break;
                case EnemyState.AttackWindup:
                    movement.Step(Time.deltaTime);
                    if (now >= phaseEnds)
                        StartAttackLunge(now, ground);
                    break;
                case EnemyState.AttackLunge:
                    UpdateAttackLunge(now);
                    break;
                case EnemyState.Attack:
                    movement.Step(Time.deltaTime);
                    if (now >= phaseEnds)
                        ChangeState(EnemyState.Recovery, now);
                    break;
                case EnemyState.Recovery:
                case EnemyState.HitReaction:
                    movement.Step(Time.deltaTime);
                    if (now >= phaseEnds)
                        ResumePursuit(now, ground);
                    break;
                case EnemyState.ReturnToSpawn:
                    if (movement.AtSpawn)
                    {
                        movement.FaceSpawn();
                        ChangeState(EnemyState.Idle, now);
                        movement.Step(Time.deltaTime);
                    }
                    else
                    {
                        if (autonomousCombat)
                            movement.FollowPursuitPath(Time.deltaTime, now, movement.SpawnPosition);
                        else
                            movement.Step(Time.deltaTime, movement.SpawnPosition);
                    }
                    break;
            }
        }

        private bool Sample(double now, bool requireFieldOfView)
        {
            if (!detection.Sample(now, target, requireFieldOfView))
                return false;

            OnPerceptionSampled?.Invoke();
            return true;
        }

        private void Chase(double now, Vector3 ground)
        {
            Sample(now, false);
            if (detection.IsVisible && movement.IsWithinHorizontalRange(ground, config.AttackRange))
            {
                StartWindup(now, ground);
                return;
            }

            movement.FollowPursuitPath(Time.deltaTime, now, ground);
        }

        private void ResumePursuit(double now, Vector3 ground)
        {
            if (Group != null)
            {
                RequestAttackSlot(true);
                if (!HasAttackSlot)
                {
                    ChangeState(EnemyState.WaitingForAttack, now);
                    return;
                }
            }

            Sample(now, false);
            if (detection.IsVisible && movement.IsWithinHorizontalRange(ground, config.AttackRange))
                StartWindup(now, ground);
            else
                ChangeState(EnemyState.Chase, now);
        }

        private void WaitForAttack(double now, Vector3 ground)
        {
            RequestAttackSlot(true);
            if (HasAttackSlot)
            {
                ResumePursuit(now, ground);
                return;
            }

            Sample(now, false);
            var groupConfig = Group.Config;
            float waitingDistance = groupConfig.WaitingDistance;

            if (!detection.IsVisible ||
                !movement.IsWithinHorizontalRange(ground, waitingDistance + 0.5f))
            {
                hasWaitingOrbitPoint = false;
                nextWaitingOrbit = now;
                movement.FollowPursuitPath(Time.deltaTime, now, ground);
                return;
            }

            movement.InvalidatePath();
            if (hasWaitingOrbitPoint &&
                (now >= waitingOrbitDeadline || movement.IsWithinHorizontalRange(waitingOrbitPoint, 0.2f)))
            {
                hasWaitingOrbitPoint = false;
                nextWaitingOrbit = now + groupConfig.WaitingOrbitPause;
            }

            if (!hasWaitingOrbitPoint && now >= nextWaitingOrbit)
            {
                hasWaitingOrbitPoint = TryChooseWaitingOrbitPoint(ground, out waitingOrbitPoint);
                waitingOrbitDeadline = now + 1.2f;
                nextWaitingOrbit = now + groupConfig.WaitingOrbitPause;
            }

            if (hasWaitingOrbitPoint)
                movement.Step(Time.deltaTime, waitingOrbitPoint, clampToArea: false, stayOnNavMesh: true);
            else
                movement.Step(Time.deltaTime);

            movement.Face(ground);
        }
        
        private bool TryChooseWaitingOrbitPoint(Vector3 ground, out Vector3 point)
        {
            var groupConfig = Group.Config;
            Vector3 radial = root.position - ground;
            radial.y = 0f;

            if (radial.sqrMagnitude < 0.001f)
                radial = -root.forward;

            float angle = groupConfig.WaitingOrbitAngle * Group.GetWaitingSide(this);
            float radius = Mathf.Max(radial.magnitude, groupConfig.WaitingDistance);
            Vector3 ringOffset = radial.normalized * radius;
            Vector3 center = new Vector3(ground.x, root.position.y, ground.z);

            Vector3 preferred = center + Quaternion.AngleAxis(angle, Vector3.up) * ringOffset;
            if (movement.TryGetWaitingOrbitPoint(preferred, out point))
                return true;

            Vector3 alternative = center + Quaternion.AngleAxis(-angle, Vector3.up) * ringOffset;
            return movement.TryGetWaitingOrbitPoint(alternative, out point);
        }

        private void RequestAttackSlot(bool request)
        {
            if (Group == null || wantsAttackSlot == request)
                return;

            wantsAttackSlot = request;
            Group.RefreshAttackSlots();
        }

        private static bool IsAttackingState(EnemyState state) =>
            state is EnemyState.Chase or EnemyState.AttackWindup or EnemyState.AttackLunge or EnemyState.Attack or EnemyState.Recovery;

        private void StartWindup(double now, Vector3 ground)
        {
            movement.Face(ground);
            committedDirection = root.forward;
            ChangeState(EnemyState.AttackWindup, now);
        }

        private void StartAttackLunge(double now, Vector3 ground)
        {
            if (config.AttackLungeDistance <= 0f)
            {
                CommitAttack(now);
                return;
            }

            movement.Face(ground);
            committedDirection = root.forward;
            lungeDestination = root.position + committedDirection * config.AttackLungeDistance;
            lungeTimeLeft = Mathf.Max(0.01f, config.AttackLungeDuration);
            lungeSpeed = config.AttackLungeDistance / lungeTimeLeft;
            ChangeState(EnemyState.AttackLunge, now);
        }

        private void UpdateAttackLunge(double now)
        {
            float stepTime = Mathf.Min(Time.deltaTime, lungeTimeLeft);
            movement.Step(stepTime, lungeDestination,
                clampToArea: false, stayOnNavMesh: true, speedOverride: lungeSpeed);

            lungeTimeLeft -= stepTime;
            if (State == EnemyState.AttackLunge && lungeTimeLeft <= 0f)
                CommitAttack(now);
        }

        private void CommitAttack(double now)
        {
            recoveryEnds = now + config.AttackRecovery;
            ChangeState(EnemyState.Attack, now);
            var result = State == EnemyState.Attack && !health.IsDefeated
                && (Group == null || HasAttackSlot)
                ? attack.Execute(target, committedDirection)
                : DamageResult.Rejected;
            OnAttackResolved?.Invoke(result);
        }

        private void ReactToDamage(DamageInfo damage)
        {
            if (health.IsDefeated)
                return;

            bool hitByTarget = autonomousCombat && target != null && target.IsAvailable && damage.Source == target.Identity;
            if (hitByTarget)
                SetHostile(target);

            if (damage.StunDuration > 0f)
            {
                ApplyStun(damage.StunDuration);
                return;
            }

            if (!hitByTarget || damage.AttackType is AttackType.Kick or AttackType.Uppercut)
                return;

            double now = Time.timeAsDouble;
            if (State == EnemyState.Chase && now >= nextHitReaction)
            {
                nextHitReaction = now + config.MinimumHitReactionInterval;
                ChangeState(EnemyState.HitReaction, now);
            }
        }

        private void Defeat()
        {
            movement.SetPhysicalPresence(false);
            registration.enabled = false;
            ChangeState(EnemyState.Defeated, Time.timeAsDouble);
        }

        private void ResetAfterDefeat()
        {
            movement.CancelForcedMovement();
            if (State == EnemyState.Defeated)
                RestoreCombatState();
        }

        internal void ResetAtSpawn()
        {
            movement.SetPhysicalPresence(false);
            root.SetPositionAndRotation(movement.SpawnPosition, movement.SpawnRotation);

            // A live target can also be reset while stunned or moving.
            bool defeated = State == EnemyState.Defeated;
            health.ResetHealth();
            if (!defeated)
                RestoreCombatState();
        }

        private void RestoreCombatState()
        {
            registration.enabled = true;
            movement.SetPhysicalPresence(true);
            nextHitReaction = 0;
            IsHostile = false;
            attackIncapacitated = false;
            resumeCombatAfterStun = false;
            stunEnds = 0d;
            ChangeState(EnemyState.ReturnToSpawn, Time.timeAsDouble);
        }
        
        public void ApplyStun(float duration)
        {
            if (!isActiveAndEnabled || health.IsDefeated ||
                !float.IsFinite(duration) || duration <= 0f)
                return;

            double now = Time.timeAsDouble;

            if (State != EnemyState.Stunned)
            {
                resumeCombatAfterStun =
                    State != EnemyState.Idle && State != EnemyState.ReturnToSpawn;

                stunEnds = now;
            }

            stunEnds = Math.Max(stunEnds, now + duration);
            ChangeState(EnemyState.Stunned, now);
        }
        
        private void BeginKickKnockback(Vector3 direction, CombatConfig kickConfig, DamageableRegistry damageables)
        {
            if (!movement.TryBeginKickKnockback(health, direction, kickConfig, damageables))
                return;

            InterruptAttackForForcedMovement();
            // Forced movement takes priority until the push and any airborne motion finish.
            if (!autonomousCombat && State == EnemyState.Idle)
                ChangeState(EnemyState.ReturnToSpawn, Time.timeAsDouble);
        }

        private void BeginUppercutLaunch(CombatConfig settings)
        {
            if (movement.TryBeginUppercutLaunch(settings))
                InterruptAttackForForcedMovement();
        }

        private void InterruptAttackForForcedMovement()
        {
            if (State is EnemyState.AttackWindup or EnemyState.AttackLunge)
                ChangeState(EnemyState.Chase, Time.timeAsDouble);
            RequestAttackSlot(false);
        }

        private void ApplyControl(float stunDuration, Vector3 pushDirection, float pushSpeed)
        {
            ApplyStun(stunDuration);
            movement.ApplyKnockback(pushDirection, pushSpeed);
        }

        private void ChangeState(EnemyState next, double now)
        {
            if (State == next)
                return;

            movement.InvalidatePath();
            State = next;
            hasWaitingOrbitPoint = false;
            nextWaitingOrbit = now;
            switch (next)
            {
                case EnemyState.Alert:
                    phaseEnds = now + config.AlertDuration;
                    break;
                case EnemyState.AttackWindup:
                    phaseEnds = now + config.AttackWindup;
                    break;
                case EnemyState.Attack:
                    phaseEnds = Math.Min(now + config.AttackDisplay, recoveryEnds);
                    break;
                case EnemyState.Recovery:
                    phaseEnds = recoveryEnds;
                    break;
                case EnemyState.HitReaction:
                    phaseEnds = now + config.HitReactionDuration;
                    RequestAttackSlot(false);
                    break;
                case EnemyState.Stunned:
                case EnemyState.ReturnToSpawn:
                case EnemyState.Defeated:
                    detection.Clear();
                    RequestAttackSlot(false);
                    break;
            }
            OnStateChanged?.Invoke(next);
            RefreshEngagement();
        }

        private void RefreshEngagement()
        {
            bool engaged = State is not (EnemyState.Idle or EnemyState.ReturnToSpawn or EnemyState.Defeated)
                && (State != EnemyState.Stunned || resumeCombatAfterStun);
            var engagedTarget = engaged && IsAlive && autonomousCombat && !attackIncapacitated &&
                target != null && target.IsAvailable ? target : null;
            if (ReferenceEquals(EngagedTarget, engagedTarget))
                return;

            EngagedTarget = engagedTarget;
            if (engagedTarget == null)
                ActiveEngagements.Remove(this);
            else
                ActiveEngagements.Add(this);

            OnEngagementChanged?.Invoke(this);
        }
    }
}
