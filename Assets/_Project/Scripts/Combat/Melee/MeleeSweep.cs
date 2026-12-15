using System;
using UnityEngine;

namespace Padik.Combat
{
    internal sealed class MeleeSweep
    {
        private readonly Collider[] nearby = new Collider[128];
        private readonly RaycastHit[] sight = new RaycastHit[32];

        private readonly EnemyHealth[] targets = new EnemyHealth[128];
        private readonly Vector3[] points = new Vector3[128];
        private readonly Vector3[] feet = new Vector3[128];

        private readonly DamageableRegistry registry;
        private readonly Collider owner;
        private readonly int layers;

        public MeleeSweep(
            DamageableRegistry registry,
            Collider owner,
            int layers)
        {
            this.registry = registry;
            this.owner = owner;
            this.layers = layers;
        }

        public float Resolve(
            Transform aim,
            MeleeAttack attack,
            AttackType attackType,
            bool final,
            Action<int, Vector3> onContact)
        {
            Vector3 origin = aim.position;

            Vector3 forward = Vector3.ProjectOnPlane(
                aim.forward, Vector3.up).normalized;

            float threshold = Mathf.Cos(
                attack.arc * Mathf.Deg2Rad * 0.5f);

            int count = Physics.OverlapSphereNonAlloc(
                origin,
                attack.reach,
                nearby,
                layers,
                QueryTriggerInteraction.Ignore);

            int found = 0;

            for (int i = 0; i < count; i++)
            {
                Collider col = nearby[i];

                if (col == owner ||
                    !registry.TryResolve(col, out var receiver) ||
                    receiver is not EnemyHealth enemy ||
                    Array.IndexOf(targets, enemy, 0, found) >= 0)
                    continue;

                Bounds bounds = col.bounds;

                Vector3 point = bounds.center +
                    Vector3.up * (bounds.extents.y * 0.25f);

                Vector3 delta = point - origin;

                Vector3 flat = Vector3.ProjectOnPlane(
                    delta, Vector3.up);

                if (Vector3.Dot(flat.normalized, forward) < threshold ||
                    bounds.SqrDistance(origin) > attack.reach * attack.reach ||
                    Obstructed(origin, delta))
                    continue;

                targets[found] = enemy;

                points[found] = ContactPoint(
                    col,
                    bounds,
                    origin,
                    aim.forward,
                    forward,
                    attack.fromRight,
                    final);

                feet[found] = new Vector3(
                    point.x,
                    bounds.min.y,
                    point.z);

                found++;
            }

            float totalDamage = 0f;
            int hits = 0;

            for (int i = 0; i < found; i++)
            {
                EnemyHealth enemy = targets[i];
                targets[i] = null;

                if (enemy == null || !enemy.CanReceiveDamage)
                    continue;

                Vector3 direction = Vector3.ProjectOnPlane(
                    feet[i] - origin, Vector3.up).normalized;

                var result = enemy.ReceiveDamage(
                    new DamageInfo(
                        attack.damage,
                        attackType,
                        origin,
                        points[i],
                        direction,
                        false,
                        owner.transform));

                if (result.Outcome != DamageOutcome.Applied)
                    continue;

                totalDamage += result.AppliedDamage;

                onContact?.Invoke(hits, points[i]);

                hits++;

                if (enemy != null && !enemy.IsDefeated)
                {
                    enemy.ApplyControl(
                        attack.stun,
                        direction,
                        attack.push);
                }
                else if (attack.slide > 0f &&
                         enemy != null &&
                         enemy.isActiveAndEnabled)
                {
                    DefeatSlide.Start(
                        enemy,
                        feet[i],
                        direction,
                        attack.slide,
                        layers);
                }
            }

            return totalDamage;
        }

        private static Vector3 ContactPoint(
            Collider target,
            Bounds bounds,
            Vector3 origin,
            Vector3 look,
            Vector3 forward,
            bool fromRight,
            bool final)
        {
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 delta = bounds.center - origin;

            float side = fromRight ? 1f : -1f;

            float pitch = look.y /
                Mathf.Max(0.1f, Vector3.Dot(look, forward));

            float slope = side * (final ? 0.35f : 0.18f);

            float height = origin.y -
                bounds.extents.y * 0.45f +
                Vector3.Dot(delta, forward) * pitch;

            float halfHeight = bounds.extents.y * 0.7f;

            Vector3 center = bounds.center;

            float baseline = Mathf.Clamp(
                height - center.y,
                -halfHeight * 0.75f,
                halfHeight * 0.75f);

            center.y += Mathf.Clamp(
                baseline + Vector3.Dot(delta, right) * slope,
                -halfHeight,
                halfHeight);

            float radius =
                Mathf.Abs(right.x) * bounds.extents.x +
                Mathf.Abs(right.z) * bounds.extents.z;

            Vector3 across =
                (right + Vector3.up * slope) * (side * radius);

            for (int i = 0; i <= 4; i++)
            {
                Vector3 ray = center +
                    across * (0.65f - 0.325f * i) - origin;

                if (target.Raycast(
                    new Ray(origin, ray.normalized),
                    out var hit,
                    ray.magnitude + radius))
                {
                    return hit.point;
                }
            }

            if (target.Raycast(
                new Ray(origin, delta.normalized),
                out var fallback,
                delta.magnitude + radius))
            {
                return fallback.point;
            }

            return target.ClosestPoint(origin);
        }

        private bool Obstructed(Vector3 origin, Vector3 delta)
        {
            int count = Physics.RaycastNonAlloc(
                origin,
                delta.normalized,
                sight,
                delta.magnitude,
                layers,
                QueryTriggerInteraction.Ignore);

            if (count == sight.Length)
                return true;

            for (int i = 0; i < count; i++)
            {
                Collider col = sight[i].collider;

                if (col != owner &&
                    (!registry.TryResolve(col, out var target) ||
                     target is not EnemyHealth))
                    return true;
            }

            return false;
        }
    }
}