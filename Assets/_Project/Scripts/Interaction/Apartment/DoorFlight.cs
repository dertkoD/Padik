using System.Collections.Generic;
using Padik.Combat;
using UnityEngine;

namespace Padik.Interaction
{
    [DisallowMultipleComponent]
    public sealed class DoorFlight : MonoBehaviour
    {
        [SerializeField] private DoorFlightConfig config;
        [SerializeField] private Rigidbody body;
        [SerializeField] private BoxCollider flightCollider;
        [SerializeField] private Collider[] mountedColliders;
        [SerializeField] private Collider playerBody;
        [SerializeField] private DamageableRegistry damageables;

        private readonly HashSet<EnemyHealth> struckEnemies = new(8);
        private Transform source;
        private Vector3 launchDirection;
        private Vector3 incomingVelocity;
        private Vector3 incomingSpin;
        private double activeUntil;
        private bool contactedEnemy;
        private bool contactedWall;

        internal void Launch(in DamageInfo kick)
        {
            launchDirection = Vector3.ProjectOnPlane(kick.Direction, Vector3.up).normalized;
            if (launchDirection == Vector3.zero)
                launchDirection = Vector3.ProjectOnPlane(transform.position - kick.AttackerPosition, Vector3.up).normalized;
            if (launchDirection == Vector3.zero)
                launchDirection = transform.forward;

            source = kick.Source;
            activeUntil = Time.timeAsDouble + config.MaxActiveDuration;
            foreach (var mounted in mountedColliders)
                mounted.enabled = false;

            flightCollider.enabled = true;
            Physics.IgnoreCollision(flightCollider, playerBody);
            body.isKinematic = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.useGravity = true;
            body.linearVelocity = launchDirection * config.LaunchSpeed + Vector3.up * config.UpwardSpeed;
            body.angularVelocity = Quaternion.LookRotation(launchDirection) * (config.AngularVelocity * Mathf.Deg2Rad);
            incomingVelocity = body.linearVelocity;
            incomingSpin = body.angularVelocity;
            enabled = true;
        }

        private void FixedUpdate()
        {
            if (Time.timeAsDouble >= activeUntil)
            {
                enabled = false;
                return;
            }

            // A target's controller can absorb the slab's momentum. Keep the floor's vertical response.
            if (contactedEnemy && !contactedWall)
            {
                body.linearVelocity = new Vector3(incomingVelocity.x, body.linearVelocity.y, incomingVelocity.z);
                body.angularVelocity = incomingSpin;
            }

            contactedEnemy = contactedWall = false;
            incomingVelocity = body.linearVelocity;
            incomingSpin = body.angularVelocity;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!enabled || Time.timeAsDouble >= activeUntil)
                return;

            if (!damageables.TryResolve(collision.collider, out var target) || target is not EnemyHealth enemy)
            {
                RecordWallContact(collision);
                return;
            }

            if (incomingVelocity.sqrMagnitude < config.MinimumImpactSpeed * config.MinimumImpactSpeed)
                return;

            Physics.IgnoreCollision(flightCollider, collision.collider);
            contactedEnemy = true;
            if (!struckEnemies.Add(enemy))
                return;

            Vector3 direction = Vector3.ProjectOnPlane(incomingVelocity, Vector3.up).normalized;
            if (direction == Vector3.zero)
                direction = launchDirection;

            Vector3 contact = collision.contactCount > 0 ? collision.GetContact(0).point : body.worldCenterOfMass;
            var impact = new DamageInfo(config.Damage, AttackType.DoorImpact, body.position,
                contact, direction, true, source);
            if (enemy.ReceiveDamage(impact).Outcome == DamageOutcome.Applied)
                enemy.ApplyControl(config.StunDuration, direction, config.KnockbackSpeed);
        }

        private void OnCollisionStay(Collision collision)
        {
            if (enabled && (!damageables.TryResolve(collision.collider, out var target) || target is not EnemyHealth))
                RecordWallContact(collision);
        }

        private void RecordWallContact(Collision collision)
        {
            for (int index = 0; index < collision.contactCount && !contactedWall; index++)
                contactedWall = Mathf.Abs(collision.GetContact(index).normal.y) < 0.707f;
        }
    }
}
