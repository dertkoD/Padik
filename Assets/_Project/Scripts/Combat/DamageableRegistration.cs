using System;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class DamageableRegistration : MonoBehaviour
    {
        [SerializeField] private DamageableRegistry registry;
        [SerializeField] private MonoBehaviour receiver;
        [SerializeField] private Collider[] colliders = Array.Empty<Collider>();

        private void OnEnable()
        {
            if (registry == null || receiver is not IDamageable target)
                return;

            foreach (var collider in colliders)
                registry.Register(collider, receiver, target);
        }

        private void OnDisable()
        {
            if (registry == null)
                return;

            foreach (var collider in colliders)
                registry.Unregister(collider, receiver);
        }
    }
}
