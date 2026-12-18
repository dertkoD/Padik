using UnityEngine;

namespace Padik.Combat
{
    public enum AttackType { Light, Heavy, Projectile, Kick, WeaponMelee, MeleeSweep, MeleeFinisher, DoorImpact, KnifeMelee, BleedTick, KnifeProjectile, EnemyImpact, Uppercut }

    public enum PunchHand { None, Left, Right }

    public enum DamageOutcome { Rejected, Applied, Blocked }

    public readonly struct DamageInfo
    {
        public float Amount { get; }
        public AttackType AttackType { get; }
        public Vector3 AttackerPosition { get; }
        public Vector3 HitPosition { get; }
        public Vector3 Direction { get; }
        public Vector3 LateralDirection { get; }
        public bool BypassesBlock { get; }
        public Transform Source { get; }
        
        public float StunDuration { get; }
        public BleedConfig Bleeding { get; }
        public bool IsValid => float.IsFinite(Amount) && Amount > 0f;

        public DamageInfo(float amount, AttackType attackType, Vector3 attackerPosition,
            Vector3 hitPosition, Vector3 direction, bool bypassesBlock,
            Transform source = null, float stunDuration = 0f, Vector3 lateralDirection = default, BleedConfig bleeding = null)
        {
            Amount = amount;
            AttackType = attackType;
            AttackerPosition = attackerPosition;
            HitPosition = hitPosition;
            Direction = direction;
            LateralDirection = lateralDirection;
            BypassesBlock = bypassesBlock;
            Source = source;
            StunDuration = stunDuration;
            Bleeding = bleeding;
        }
    }

    public readonly struct DamageResult
    {
        public DamageOutcome Outcome { get; }
        public float AppliedDamage { get; }

        private DamageResult(DamageOutcome outcome, float appliedDamage)
        {
            Outcome = outcome;
            AppliedDamage = appliedDamage;
        }

        public static DamageResult Rejected => default;
        public static DamageResult Blocked => new(DamageOutcome.Blocked, 0f);
        public static DamageResult Applied(float amount) => new(DamageOutcome.Applied, amount);
    }

    public interface IDamageable
    {
        bool CanReceiveDamage { get; }
        DamageResult ReceiveDamage(in DamageInfo damage);
    }
}
