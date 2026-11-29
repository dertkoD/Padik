using System;
using UnityEngine;

namespace Padik.Inventory
{
    public sealed class BottleProjectile : MonoBehaviour
    {
        [SerializeField] private Rigidbody body;
        [SerializeField] private Collider bottleCollider;
        [SerializeField, Min(0.1f)] private float lifetime = 4f;
        
        private bool launched;

        private void Awake()
        {
            body.isKinematic = true;
            bottleCollider.enabled = false;
        }

        public void Launch(Vector3 velocity, Collider playerCollider)
        {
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

        private void OncollisionEnter(Collision collision)
        {
            if (launched)
                Destroy(gameObject);
        }
    }
}
