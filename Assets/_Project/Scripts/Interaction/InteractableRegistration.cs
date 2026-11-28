using UnityEngine;

namespace Padik.Interaction
{
    [DisallowMultipleComponent]
    public sealed class InteractableRegistration : MonoBehaviour
    {
        [SerializeField] private InteractionRegistry registry;
        [SerializeField] private MonoBehaviour interactable;
        [SerializeField] private Collider[] colliders = System.Array.Empty<Collider>();

        private IInteractable registeredTarget;

        private void OnEnable()
        {
            registeredTarget = interactable as IInteractable;
            if (registeredTarget == null || registry == null)
                return;

            foreach (var collider in colliders)
                registry.Register(collider, registeredTarget);
        }

        private void OnDisable()
        {
            if (registeredTarget == null || registry == null)
                return;

            foreach (var collider in colliders)
                registry.Unregister(collider, registeredTarget);
            registeredTarget = null;
        }
    }
}
