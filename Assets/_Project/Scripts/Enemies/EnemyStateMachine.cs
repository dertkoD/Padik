using System;
using Padik.Combat;
using UnityEngine;

namespace Padik.Enemies
{
    public enum EnemyState { Idle, Alert, Chase, AttackWindup, Attack,
        Recovery, HitReaction, ReturnToSpawn, Defeated, Stunned }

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

        private Transform root;
        private double phaseEnds;
        private double recoveryEnds;
        private double nextHitReaction;
        private double lastVisible;
        private float stalledFor;
        private bool autonomousCombat = true;
        private Vector3 committedDirection;
        private double stunEnds;
        private bool resumeCombatAfterStun;

        public EnemyState State { get; private set; }
        public bool IsAutomaticAggressionEnabled => automaticAggression;
        public bool IsAutonomousCombatEnabled => autonomousCombat;
        public float TargetDistance => target != null && target.IsAvailable
            ? Vector3.Distance(root.position, target.GroundPosition) : 0f;
        public event Action<EnemyState> OnStateChanged;
        public event Action OnPerceptionSampled;
        public event Action<DamageResult> OnAttackResolved;

        private void Awake() => root = transform;

        private void OnEnable()
        {
            health.OnDamageApplied += ReactToDamage;
            health.OnDefeated += Defeat;
            health.OnHealthReset += ResetAfterDefeat;
            health.OnControlApplied += ApplyControl;
        }

        private void OnDisable()
        {
            health.OnDamageApplied -= ReactToDamage;
            health.OnDefeated -= Defeat;
            health.OnHealthReset -= ResetAfterDefeat;
            health.OnControlApplied -= ApplyControl;
        }

        public void SetAutomaticAggression(bool enabled) => automaticAggression = enabled;

        public void SetAutonomousCombatEnabled(bool enabled )
        {
            autonomousCombat = enabled;
            if (!enabled && State != EnemyState.Idle && State != EnemyState.Defeated & State != EnemyState.Stunned)
            {
                ChangeState(EnemyState.ReturnToSpawn, Time.timeAsDouble);
            }
        }

        public void SetHostile(EnemyTarget newTarget)
        {
            if (!autonomousCombat || health.IsDefeated || newTarget == null || !newTarget.IsAvailable)
                return;
            
            if (State == EnemyState.Stunned)
            {
                target = newTarget;
                resumeCombatAfterStun = true;
                return;
            }

            if (target == newTarget && State != EnemyState.Idle && State != EnemyState.ReturnToSpawn)
                return;

            target = newTarget;
            detection.Clear();
            ChangeState(EnemyState.Alert, Time.timeAsDouble);
        }

        private void Update()
        {
            if (State == EnemyState.Defeated)
                return;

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
            if (!canEngage && State != EnemyState.Idle && State != EnemyState.ReturnToSpawn)
                ChangeState(EnemyState.ReturnToSpawn, now);

            Vector3 ground = canEngage ? target.GroundPosition : default;
            switch (State)
            {
                case EnemyState.Idle:
                    if (canEngage && automaticAggression && movement.Contains(ground) && Sample(now, true) && detection.IsVisible)
                        ChangeState(EnemyState.Alert, now);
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
                case EnemyState.AttackWindup:
                    movement.Step(Time.deltaTime);
                    if (now >= phaseEnds)
                        CommitAttack(now, ground);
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
                        movement.Step(Time.deltaTime, movement.SpawnPosition);
                    }
                    break;
            }
        }

        private bool Sample(double now, bool requireFieldOfView)
        {
            if (!detection.Sample(now, target, requireFieldOfView))
                return false;

            if (detection.IsVisible)
                lastVisible = now;

            OnPerceptionSampled?.Invoke();
            return true;
        }

        private void Chase(double now, Vector3 ground)
        {
            Sample(now, false);
            if (!movement.Contains(ground) || now - lastVisible >= config.UnreachableTimeout || stalledFor >= config.UnreachableTimeout)
            {
                ChangeState(EnemyState.ReturnToSpawn, now);
                return;
            }

            if (detection.IsVisible && movement.IsWithinHorizontalRange(ground, config.AttackRange))
            {
                StartWindup(now, ground);
                return;
            }

            Vector3 destination = detection.IsVisible ? ground
                : detection.HasLastSeenPosition ? detection.LastSeenPosition : root.position;
            float moved = movement.Step(Time.deltaTime, destination);
            stalledFor = moved > config.MovementSpeed * Time.deltaTime * 0.1f ? 0f : stalledFor + Time.deltaTime;
        }

        private void ResumePursuit(double now, Vector3 ground)
        {
            if (!movement.Contains(ground))
            {
                ChangeState(EnemyState.ReturnToSpawn, now);
                return;
            }

            Sample(now, false);
            if (detection.IsVisible && movement.IsWithinHorizontalRange(ground, config.AttackRange))
                StartWindup(now, ground);
            else
                ChangeState(EnemyState.Chase, now);
        }

        private void StartWindup(double now, Vector3 ground)
        {
            movement.Face(ground);
            committedDirection = root.forward;
            ChangeState(EnemyState.AttackWindup, now);
        }

        private void CommitAttack(double now, Vector3 ground)
        {
            recoveryEnds = now + config.AttackRecovery;
            ChangeState(EnemyState.Attack, now);
            var result = State == EnemyState.Attack && !health.IsDefeated && movement.Contains(ground)
                ? attack.Execute(target, committedDirection)
                : DamageResult.Rejected;
            OnAttackResolved?.Invoke(result);
        }

        private void ReactToDamage(DamageInfo damage)
        {
            if (damage.StunDuration > 0f)
            {
                if (target != null && damage.Source == target.Identity &&
                    (State == EnemyState.Idle || State == EnemyState.ReturnToSpawn))
                {
                    SetHostile(target);
                }

                ApplyStun(damage.StunDuration);
                return;
            }
            
            if (!autonomousCombat || health.IsDefeated || target == null || !target.IsAvailable || damage.Source != target.Identity)
                return;

            if (State == EnemyState.Idle || State == EnemyState.ReturnToSpawn)
            {
                SetHostile(target);
                return;
            }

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
            if (State != EnemyState.Defeated)
                return;

            registration.enabled = true;
            movement.SetPhysicalPresence(true);
            nextHitReaction = 0;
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
        
        private void ApplyControl(float stunDuration, Vector3 pushDirection, float pushSpeed)
        {
            ApplyStun(stunDuration);
            movement.ApplyKnockback(pushDirection, pushSpeed);
        }

        private void ChangeState(EnemyState next, double now)
        {
            if (State == next)
                return;

            State = next;
            switch (next)
            {
                case EnemyState.Alert:
                    phaseEnds = now + config.AlertDuration;
                    stalledFor = 0f;
                    lastVisible = now;
                    break;
                case EnemyState.AttackWindup:
                    phaseEnds = now + config.AttackWindup;
                    break;
                case EnemyState.Attack:
                    phaseEnds = Math.Min(now + config.AttackDisplay, recoveryEnds);
                    break;
                case EnemyState.Recovery:
                    phaseEnds = recoveryEnds;
                    stalledFor = 0f;
                    lastVisible = now;
                    break;
                case EnemyState.HitReaction:
                    phaseEnds = now + config.HitReactionDuration;
                    break;
                case EnemyState.ReturnToSpawn:
                case EnemyState.Defeated:
                    detection.Clear();
                    break;
            }
            OnStateChanged?.Invoke(next);
        }
    }
}
