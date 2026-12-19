using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    [MovedFrom(true, "Padik.Combat", "Padik.Runtime", "BottleProjectile")]
    public sealed class WeaponProjectile : MonoBehaviour
    {
        [SerializeField] private LayerMask impactLayers = Physics.DefaultRaycastLayers;
        [SerializeField] private ParticleSystem shatter;

        private readonly RaycastHit[] sweepHits = new RaycastHit[16];
        private readonly Collider[] startingOverlaps = new Collider[16];
        private WeaponConfig config;
        private DamageableRegistry damageables;
        private Collider thrower;
        private Vector3 origin;
        private Vector3 velocity;
        private float distanceLeft;

        internal void Launch(Vector3 start, Vector3 aimDirection, Collider owner, DamageableRegistry registry,
            WeaponConfig weapon, float charge)
        {
            config = weapon;
            thrower = owner;
            damageables = registry;
            origin = start;
            float speed = Mathf.Lerp(config.MinThrowSpeed, config.MaxThrowSpeed, charge);
            velocity = aimDirection * speed + Vector3.up * config.ThrowUpwardSpeed;
            distanceLeft = Mathf.Lerp(config.MaximumThrowDistance, config.MaxChargedThrowDistance, charge);
            transform.SetPositionAndRotation(start, Quaternion.LookRotation(aimDirection));
            gameObject.SetActive(true);

            int count = Physics.OverlapSphereNonAlloc(start, config.ThrowCollisionRadius, startingOverlaps, impactLayers,
                QueryTriggerInteraction.Ignore);
            if (count == startingOverlaps.Length)
            {
                gameObject.SetActive(false);
                return;
            }

            Collider overlappedEnemy = null;
            for (int i = 0; i < count; i++)
            {
                var overlap = startingOverlaps[i];
                if (overlap == thrower)
                    continue;

                if (!damageables.TryResolve(overlap, out var target) || !IsEnemyTarget(target, config))
                {
                    Impact(overlap, OverlapPoint(overlap, start));
                    return;
                }

                overlappedEnemy = overlap;
            }

            if (overlappedEnemy != null)
                Impact(overlappedEnemy, OverlapPoint(overlappedEnemy, start));
        }

        private void OnDisable() => config = null;

        private void FixedUpdate()
        {
            if (config == null)
                return;

            float elapsed = Time.fixedDeltaTime;
            Vector3 velocityChange = Vector3.down * (config.ThrowGravityAcceleration * elapsed);
            Vector3 displacement = (velocity + velocityChange * 0.5f) * elapsed;
            velocity += velocityChange;
            float distance = displacement.magnitude;
            if (distance <= float.Epsilon)
                return;

            Vector3 direction = displacement / distance;
            float step = Mathf.Min(distanceLeft, distance);
            int count = Physics.SphereCastNonAlloc(transform.position, config.ThrowCollisionRadius, direction, sweepHits, step,
                impactLayers, QueryTriggerInteraction.Ignore);
            if (count == sweepHits.Length)
            {
                gameObject.SetActive(false);
                return;
            }

            RaycastHit nearest = default;
            float nearestDistance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var hit = sweepHits[i];
                if (hit.collider == thrower || hit.distance >= nearestDistance)
                    continue;

                nearest = hit;
                nearestDistance = hit.distance;
            }

            if (nearest.collider != null)
            {
                Impact(nearest.collider, nearest.point);
                return;
            }

            transform.SetPositionAndRotation(transform.position + direction * step,
                transform.rotation * Quaternion.Euler(config.ThrowAngularVelocity * elapsed));
            distanceLeft -= step;
            if (distanceLeft <= 0f)
                gameObject.SetActive(false);
        }

        private void Impact(Collider collider, Vector3 point)
        {
            var weapon = config;
            if (weapon == null)
                return;

            gameObject.SetActive(false);
            PlayShatter(point);
            if (!damageables.TryResolve(collider, out var target) || !IsEnemyTarget(target, weapon))
                return;

            if (weapon.Kind == WeaponKind.Knife)
            {
                target.ReceiveDamage(new DamageInfo(weapon.ThrowDamage, AttackType.KnifeProjectile, origin, point,
                    velocity.normalized, false, thrower.transform, bleeding: weapon.Bleeding));
            }
            else if (target is EnemyHealth enemy)
            {
                if (weapon.ThrowDamage > 0f)
                    enemy.ReceiveDamage(new DamageInfo(weapon.ThrowDamage, AttackType.Projectile, origin, point,
                        velocity.normalized, false, thrower.transform, weapon.ThrowStunDuration));
                else
                    enemy.ApplyControl(weapon.ThrowStunDuration, Vector3.zero, 0f);
            }
        }

        private static bool IsEnemyTarget(IDamageable target, WeaponConfig weapon) =>
            target is EnemyHealth || (weapon.Kind == WeaponKind.Knife && target is TrainingDummyDamageReceiver);

        internal void PlayShatter(Vector3 point)
        {
            if (shatter == null)
                return;

            shatter.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            shatter.transform.position = point;
            shatter.Play(true);
        }

        private static Vector3 OverlapPoint(Collider collider, Vector3 position) =>
            collider is BoxCollider or SphereCollider or CapsuleCollider
                || collider is MeshCollider { convex: true }
                ? collider.ClosestPoint(position)
                : position;
    }
}
