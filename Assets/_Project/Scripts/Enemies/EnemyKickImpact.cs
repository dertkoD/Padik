using System.Collections.Generic;
using Padik.Combat;
using UnityEngine;

namespace Padik.Enemies
{
    internal sealed class EnemyKickImpact
    {
        private readonly HashSet<EnemyHealth> struck = new(8);
        private readonly List<(EnemyHealth enemy, Vector3 point)> contacts = new(8);
        private EnemyHealth source;
        private CombatConfig config;
        private DamageableRegistry damageables;
        private float walkableNormalY;
        private Vector3 incomingVelocity;
        private Vector3 remainingVelocity;
        private bool contactedObstacle;

        public bool IsActive => config != null;
        public bool IsMoving { get; private set; }

        public void Begin(EnemyHealth enemy, CombatConfig kickConfig, DamageableRegistry registry, float walkableNormal)
        {
            Clear();
            source = enemy;
            config = kickConfig;
            damageables = registry;
            walkableNormalY = walkableNormal;
        }

        public void BeginStep(Vector3 velocity)
        {
            incomingVelocity = remainingVelocity = velocity;
            contactedObstacle = false;
            IsMoving = true;
        }

        public void Collect(Collider collider, Vector3 point, Vector3 normal)
        {
            if (collider.isTrigger || normal.y >= walkableNormalY)
                return;

            Vector3 sideNormal = new Vector3(normal.x, 0f, normal.z).normalized;
            if (Vector3.Dot(incomingVelocity, sideNormal) >= -0.001f)
                return;

            if (damageables.TryResolve(collider, out var target) && target is EnemyHealth enemy && enemy != source)
            {
                if (struck.Add(enemy))
                    contacts.Add((enemy, point));

                // Keep the tangent so a glancing impact can reach another enemy.
                float intoEnemy = Vector3.Dot(remainingVelocity, sideNormal);
                if (intoEnemy < 0f)
                    remainingVelocity -= sideNormal * intoEnemy;
            }
            else if (collider is not CharacterController)
            {
                contactedObstacle = true;
            }
        }

        public Vector3 ResolveStep(Vector3 start, Vector3 displacement, Vector3 requested, CollisionFlags flags)
        {
            IsMoving = false;
            if (!IsActive)
                return Vector3.zero;

            // The controller can report a riser while successfully stepping up it.
            Vector3 direction = incomingVelocity.normalized;
            float lostDistance = requested.magnitude - Vector3.Dot(displacement, direction);
            bool stoppedByObstacle = contactedObstacle && (flags & CollisionFlags.Sides) != 0
                && lostDistance > Mathf.Min(0.015f, requested.magnitude * 0.2f);

            var settings = config;
            var owner = source;
            float sourceStun = stoppedByObstacle ? settings.WallCollisionStunDuration : 0f;
            for (int i = 0; i < contacts.Count && owner.CanReceiveDamage; i++)
            {
                var (enemy, point) = contacts[i];
                if (enemy == null || !enemy.CanReceiveDamage)
                    continue;

                if (settings.EnemyCollisionDamage > 0f)
                    enemy.ReceiveDamage(new DamageInfo(settings.EnemyCollisionDamage, AttackType.EnemyImpact,
                        start, point, direction, true, owner.transform));

                enemy.ApplyControl(settings.EnemyCollisionStunDuration, Vector3.zero, 0f);
                sourceStun = Mathf.Max(sourceStun, settings.EnemyCollisionStunDuration);
            }

            contacts.Clear();
            if (sourceStun > 0f)
                owner.ApplyControl(sourceStun, Vector3.zero, 0f);

            return stoppedByObstacle ? Vector3.zero : remainingVelocity;
        }

        public void Clear()
        {
            IsMoving = false;
            config = null;
            source = null;
            damageables = null;
            struck.Clear();
            contacts.Clear();
        }
    }
}
