using Padik.Combat;
using Padik.Health;
using Unity.Cinemachine;
using UnityEngine;

namespace Padik.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerCombatImpulse : MonoBehaviour
    {
        [SerializeField] private PlayerGameFeelConfig config;
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private PlayerBlock block;
        [SerializeField] private PlayerDamageReceiver damageReceiver;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private CinemachineImpulseListener listener;

        private readonly CinemachineImpulseDefinition signal = new()
        {
            ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform,
            ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Custom,
            CustomImpulseShape = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f)
        };
        private CinemachineImpulseManager.ImpulseEvent activeImpulse;
        private float activeStart;
        private float activeEnd;
        private float damageSide;
        private int blockBreakFrame;

        private void OnEnable()
        {
            damageSide = -1f;
            blockBreakFrame = -1;
            combat.OnAttackResolved += ResolveAttack;
            damageReceiver.OnDamageReceived += ResolveIncoming;
            block.OnBlockBroken += ResolveBlockBreak;
            health.OnHealthLost += ResolveHealthLoss;
            health.OnDied += StopImpulse;
        }

        private void OnDisable()
        {
            combat.OnAttackResolved -= ResolveAttack;
            damageReceiver.OnDamageReceived -= ResolveIncoming;
            block.OnBlockBroken -= ResolveBlockBreak;
            health.OnHealthLost -= ResolveHealthLoss;
            health.OnDied -= StopImpulse;
            StopImpulse();
        }

        private void ResolveAttack(AttackReport report)
        {
            if (report.Outcome != AttackOutcome.Hit)
                return;

            switch (report.Type)
            {
                case AttackType.MeleeSweep:
                case AttackType.Light:
                case AttackType.KnifeMelee:
                    Emit(config.LightHit);
                    break;
                case AttackType.MeleeFinisher:
                case AttackType.Kick:
                    Emit(config.KickHit);
                    break;
                case AttackType.Uppercut:
                    if (report.HitEnemy)
                        Emit(config.UppercutHit);
                    break;
                case AttackType.WeaponMelee:
                    Emit(config.BottleHit);
                    break;
            }
        }

        private void ResolveIncoming(DamageInfo damage, DamageResult result)
        {
            if (result.Outcome == DamageOutcome.Blocked)
                Emit(config.Block);
        }

        private void ResolveBlockBreak()
        {
            if (Emit(config.BlockBreak))
                blockBreakFrame = Time.frameCount;
        }

        private void ResolveHealthLoss()
        {
            if (!health.IsDead && Time.frameCount != blockBreakFrame && Emit(config.IncomingDamage, damageSide))
                damageSide = -damageSide;
        }

        private bool Emit(PlayerGameFeelConfig.CombatImpulse reaction, float side = 1f)
        {
            if (!reaction.Enabled || !listener.isActiveAndEnabled || reaction.Displacement == Vector3.zero)
                return false;

            StopImpulse();
            signal.ImpulseChannel = listener.ChannelMask;
            signal.ImpulseDuration = reaction.Duration;
            Vector3 displacement = reaction.Displacement;
            displacement.x *= side;
            activeImpulse = signal.CreateAndReturnEvent(listener.transform.position, displacement);
            if (activeImpulse == null)
                return false;

            activeStart = activeImpulse.StartTime;
            activeEnd = activeStart + reaction.Duration;
            return true;
        }

        private void StopImpulse()
        {
            if (activeImpulse == null)
                return;

            // Cinemachine recycles events. Cancel only our still-current signal.
            float now = CinemachineImpulseManager.Instance.CurrentTime;
            if (now < activeEnd && activeImpulse.StartTime == activeStart && activeImpulse.Channel == listener.ChannelMask)
                activeImpulse.Cancel(now, forceNoDecay: true);

            activeImpulse = null;
        }
    }
}
