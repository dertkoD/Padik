using Padik.Combat;
using UnityEngine;

namespace Padik.Enemies
{
    public sealed class EnemyTarget : MonoBehaviour
    {
        [SerializeField] private CharacterController body;
        [SerializeField] private PlayerDamageReceiver receiver;

        private Vector3 footOffset;
        public Collider Body => body;
        public IDamageable DamageReceiver => receiver;
        public Transform Identity { get; private set; }
        public Vector3 GroundPosition => Identity.TransformPoint(footOffset);
        public Vector3 AimPosition => body.bounds.center;
        public bool IsAvailable => isActiveAndEnabled && body.enabled && receiver.CanReceiveDamage;

        private void Awake()
        {
            Identity = transform;
            footOffset = body.center - Vector3.up * (body.height * 0.5f);
        }
    }
}
