using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class BottleProjectile : MonoBehaviour
    {
        [SerializeField, Min(0.01f), Tooltip("Swept collision radius of this bottle model in Unity units.")]
        private float radius = 0.085f;
        [SerializeField] private LayerMask impactLayers = Physics.DefaultRaycastLayers;

        private readonly RaycastHit[] sweepHits = new RaycastHit[16];
        private readonly Collider[] startingOverlaps = new Collider[16];
        private WeaponConfig config;
        private DamageableRegistry damageables;
        private Collider thrower;
        private Vector3 origin;
        private Vector3 direction;
        private float distanceLeft;

        internal void Launch(Vector3 start, Vector3 aimDirection, Collider owner, DamageableRegistry registry,
            WeaponConfig weapon)
        {
            config = weapon;
            thrower = owner;
            damageables = registry;
            origin = start;
            direction = aimDirection;
            distanceLeft = config.MaximumThrowDistance;
            transform.SetPositionAndRotation(start, Quaternion.LookRotation(direction));
            gameObject.SetActive(true);

            int count = Physics.OverlapSphereNonAlloc(start, radius, startingOverlaps, impactLayers,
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

                if (!damageables.TryResolve(overlap, out var target) || target is not EnemyHealth)
                {
                    gameObject.SetActive(false);
                    return;
                }

                overlappedEnemy = overlap;
            }

            if (overlappedEnemy != null)
                Impact(overlappedEnemy, start);
        }

        private void FixedUpdate()
        {
            if (config == null)
                return;

            float step = Mathf.Min(distanceLeft, config.ThrowSpeed * Time.fixedDeltaTime);
            int count = Physics.SphereCastNonAlloc(transform.position, radius, direction, sweepHits, step,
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

            transform.position += direction * step;
            distanceLeft -= step;
            if (distanceLeft <= 0f)
                gameObject.SetActive(false);
        }

        private void Impact(Collider collider, Vector3 point)
        {
            gameObject.SetActive(false);
            if (!damageables.TryResolve(collider, out var target) || target is not EnemyHealth enemy)
                return;

            if (config.ThrowDamage > 0f)
            {
                enemy.ReceiveDamage(new DamageInfo(config.ThrowDamage, AttackType.Projectile, origin, point,
                    direction, false, thrower.transform, config.ThrowStunDuration));
            }
            else
            {
                enemy.ApplyControl(config.ThrowStunDuration, Vector3.zero, 0f);
            }
        }
    }
}
