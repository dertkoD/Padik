using UnityEngine;

namespace Padik.Interaction
{
    internal static class PickupAccess
    {
        public static bool HasClearPath(Collider playerBody, Transform groundVisual)
        {
            // Cast from inside the upper part of the player capsule so tabletops don't hide their pickups.
            Bounds bounds = playerBody.bounds;
            Vector3 origin = bounds.center + Vector3.up * (bounds.extents.y - bounds.extents.x);
            return !Physics.Linecast(origin, groundVisual.position, ~0, QueryTriggerInteraction.Ignore);
        }
    }
}
