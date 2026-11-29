using System;
using UnityEngine;
using Padik.Combat;

namespace Padik.Inventory
{
    public sealed class BottleProjectile : MonoBehaviour
    {
        [SerializeField] private Rigidbody body;
        [SerializeField] private Collider bottleCollider;
        [SerializeField, Min(0.1f)] private float lifetime = 4f;
        [SerializeField] private GameObject breakEffect;
        [SerializeField, Min(0.1f)] private float hitDamage = 4f;
        [SerializeField, Min(0f)] private float stunDuration = 0.3f;
        
        private bool launched;
        private DamageableRegistry damageables;
        private Transform damageSource;
        private Vector3 throwOrigin;
        private Vector3 throwDirection;

        private void Awake()
        {
            body.isKinematic = true;
            bottleCollider.enabled = false;
        }

        public void Launch(Vector3 velocity, Collider playerCollider,
            DamageableRegistry registry)
        {
            damageables = registry;
            damageSource = playerCollider.transform;
            throwOrigin = transform.position;
            throwDirection = velocity.normalized;
            
            transform.SetParent(null, true);
            
            bottleCollider.enabled = true;
            Physics.IgnoreCollision(bottleCollider, playerCollider);
            
            body.isKinematic = false;
            body.useGravity = true;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            launched = true;
            
            body.linearVelocity = velocity;
            body.angularVelocity = transform.right * 8f;
            
            Destroy(gameObject, lifetime);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!launched)
                return;

            launched = false;

            if (collision.contactCount > 0)
            {
                ContactPoint hit = collision.GetContact(0);

                if (damageables != null &&
                    damageables.TryResolve(collision.collider, out var target))
                {
                    target.ReceiveDamage(new DamageInfo(
                        hitDamage, AttackType.Light, throwOrigin, hit.point,
                        throwDirection, false, damageSource, stunDuration));
                }

                if (breakEffect != null)
                    Instantiate(breakEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }

            Destroy(gameObject);
        }
    }
}
