using System.Collections.Generic;
using UnityEngine;

namespace Padik.Interaction
{
    [DisallowMultipleComponent]
    public sealed class InteractionRegistry : MonoBehaviour
    {
        private readonly Dictionary<Collider, IInteractable> targets = new();

        internal void Register(Collider collider, IInteractable target)
        {
            if (collider != null)
                targets.TryAdd(collider, target);
        }

        internal void Unregister(Collider collider, IInteractable target)
        {
            if (!ReferenceEquals(collider, null) && targets.TryGetValue(collider, out var registered)
                && ReferenceEquals(registered, target))
                targets.Remove(collider);
        }

        internal bool TryResolve(Collider collider, out IInteractable target)
        {
            return targets.TryGetValue(collider, out target);
        }
    }
}
