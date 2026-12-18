using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class MeleeHitDetector : MonoBehaviour
    {
        [SerializeField] private CombatConfig config;
        [SerializeField] private Transform aimPivot;
        [SerializeField] private Collider ownCollider;
        [SerializeField] private DamageableRegistry registry;
        [SerializeField] private LayerMask hitLayers = Physics.DefaultRaycastLayers;

        private readonly Collider[] overlaps = new Collider[16];
        private readonly RaycastHit[] sweepHits = new RaycastHit[16];
        private readonly RaycastHit[] sightHits = new RaycastHit[16];
        private Transform damageSource;

        private void Awake() => damageSource = ownCollider.transform;

        public bool TryStrike(AttackType attackType, out DamageResult result) =>
            TryStrike(attackType, PunchHand.None, out result, out _);

        public bool TryStrike(AttackType attackType, out DamageResult result, out bool successfulEnemyHit) =>
            TryStrike(attackType, PunchHand.None, out result, out successfulEnemyHit);

        public bool TryStrike(AttackType attackType, PunchHand punchHand, out DamageResult result, out bool successfulEnemyHit) =>
            TryStrike(attackType, null, punchHand, out result, out successfulEnemyHit, out _);

        public bool TryWeaponStrike(WeaponConfig weapon, out DamageResult result, out bool successfulEnemyHit,
            out Vector3 contact) =>
            TryStrike(weapon.Kind == WeaponKind.Knife ? AttackType.KnifeMelee : AttackType.WeaponMelee,
                weapon, PunchHand.None, out result, out successfulEnemyHit, out contact);

        private bool TryStrike(AttackType attackType, WeaponConfig weapon, PunchHand punchHand,
            out DamageResult result, out bool successfulEnemyHit, out Vector3 contact)
        {
            result = DamageResult.Rejected;
            successfulEnemyHit = false;
            contact = default;
            float range = weapon != null && weapon.MeleeRange > 0f ? weapon.MeleeRange : config.AttackRange;
            if (range <= 0f || config.AttackRadius <= 0f)
                return false;

            Vector3 origin = aimPivot.position;
            Ray ray = new(origin, aimPivot.forward);

            // A sphere cast alone does not report all colliders already overlapping its start.
            int overlapCount = Physics.OverlapSphereNonAlloc(origin, config.AttackRadius, overlaps,
                hitLayers, QueryTriggerInteraction.Ignore);
            int sweepCount = Physics.SphereCastNonAlloc(ray, config.AttackRadius, sweepHits,
                range, hitLayers, QueryTriggerInteraction.Ignore);
            if (overlapCount == overlaps.Length || sweepCount == sweepHits.Length)
                return false;

            IDamageable best = null;
            float bestDistanceSquared = range * range;
            for (int i = 0; i < overlapCount; i++)
            {
                Collider collider = overlaps[i];
                if (!Resolve(collider, out var target))
                    continue;

                Vector3 point = collider is MeshCollider mesh && !mesh.convex
                    ? collider.bounds.center
                    : collider.ClosestPoint(origin);
                if ((point - origin).sqrMagnitude < 0.000001f)
                    point = collider.bounds.center;
                Choose(target, point, ray, ref best, ref contact, ref bestDistanceSquared);
            }

            for (int i = 0; i < sweepCount; i++)
            {
                RaycastHit hit = sweepHits[i];
                if (hit.distance > 0f && Resolve(hit.collider, out var target))
                    Choose(target, hit.point, ray, ref best, ref contact, ref bestDistanceSquared);
            }

            if (best == null || !HasLineOfSight(origin, contact, best))
                return false;

            bool kick = attackType == AttackType.Kick;
            float damage = weapon != null ? weapon.MeleeDamage : attackType switch
            {
                AttackType.Kick => config.KickDamage,
                AttackType.Uppercut => config.UppercutDamage,
                _ => config.LightDamage
            };
            float stunDuration = weapon != null ? weapon.MeleeStunDuration : 0f;
            Vector3 lateralDirection = punchHand switch
            {
                PunchHand.Left => aimPivot.right,
                PunchHand.Right => -aimPivot.right,
                _ => Vector3.zero
            };
            result = best.ReceiveDamage(new DamageInfo(damage, attackType, origin, contact, ray.direction,
                kick, damageSource, stunDuration, lateralDirection, weapon != null ? weapon.Bleeding : null));
            successfulEnemyHit = result.Outcome == DamageOutcome.Applied &&
                (best is EnemyHealth || (attackType == AttackType.KnifeMelee && best is TrainingDummyDamageReceiver));
            if (successfulEnemyHit && best is EnemyHealth enemy)
            {
                if (kick)
                    enemy.ApplyKickKnockback(contact - damageSource.position, config, registry);
                else if (attackType == AttackType.Uppercut)
                    enemy.ApplyUppercutLaunch(config);
            }

            return true;
        }

        private bool Resolve(Collider collider, out IDamageable target)
        {
            if (collider != ownCollider && registry.TryResolve(collider, out target))
                return true;

            target = null;
            return false;
        }

        private static void Choose(IDamageable target, Vector3 point, Ray ray,
            ref IDamageable best, ref Vector3 contact, ref float bestDistanceSquared)
        {
            Vector3 offset = point - ray.origin;
            float distanceSquared = offset.sqrMagnitude;
            if (distanceSquared > bestDistanceSquared || Vector3.Dot(offset, ray.direction) < 0f)
                return;

            best = target;
            contact = point;
            bestDistanceSquared = distanceSquared;
        }

        private bool HasLineOfSight(Vector3 origin, Vector3 contact, IDamageable target)
        {
            Vector3 offset = contact - origin;
            float distance = offset.magnitude;
            if (distance < 0.001f)
                return false;

            int count = Physics.RaycastNonAlloc(origin, offset / distance, sightHits,
                distance + 0.01f, hitLayers, QueryTriggerInteraction.Ignore);
            if (count == sightHits.Length)
                return false;

            Collider nearest = null;
            float nearestDistance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var hit = sightHits[i];
                if (hit.collider != ownCollider && hit.distance < nearestDistance)
                {
                    nearest = hit.collider;
                    nearestDistance = hit.distance;
                }
            }

            return nearest == null || (registry.TryResolve(nearest, out var resolved) && ReferenceEquals(target, resolved));
        }

        private void OnDrawGizmosSelected()
        {
            if (aimPivot == null || config == null)
                return;

            Vector3 start = aimPivot.position;
            Vector3 end = start + aimPivot.forward * config.AttackRange;
            Gizmos.color = new Color(1f, 0.7f, 0.2f);
            Gizmos.DrawLine(start, end);
            Gizmos.DrawWireSphere(start, config.AttackRadius);
            Gizmos.DrawWireSphere(end, config.AttackRadius);
        }
    }
}
