using System.Collections.Generic;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class DamageableRegistry : MonoBehaviour
    {
        private readonly Dictionary<Collider, (MonoBehaviour owner, IDamageable target)> targets = new();

        internal void Register(Collider collider, MonoBehaviour owner, IDamageable target)
        {
            if (collider != null)
                targets.TryAdd(collider, (owner, target));
        }

        internal void Unregister(Collider collider, MonoBehaviour owner)
        {
            if (!ReferenceEquals(collider, null) && targets.TryGetValue(collider, out var entry)
                && ReferenceEquals(owner, entry.owner))
                targets.Remove(collider);
        }

        public bool TryResolve(Collider collider, out IDamageable target)
        {
            if (collider != null && targets.TryGetValue(collider, out var entry)
                && entry.owner != null && entry.owner.isActiveAndEnabled && entry.target.CanReceiveDamage)
            {
                target = entry.target;
                return true;
            }

            target = null;
            return false;
        }
    }
}
