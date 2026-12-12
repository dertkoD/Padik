using System;
using Padik.Health;
using Padik.Player;
using UnityEngine;

namespace Padik.Interaction
{
    [DisallowMultipleComponent]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private InteractionRegistry registry;
        [SerializeField, Min(0f)] private float interactionDistance = 8f;
        [SerializeField] private LayerMask collisionMask = Physics.DefaultRaycastLayers;

        private static readonly Vector3 ViewportCenter = new(0.5f, 0.5f, 0f);
        private bool interactionEnabled = true;

        public IInteractable FocusedTarget { get; private set; }
        public event Action<IInteractable> OnFocusChanged;

        private void OnEnable()
        {
            health.OnDied += ClearFocus;
        }

        private void OnDisable()
        {
            health.OnDied -= ClearFocus;
            ClearFocus();
        }

        public void SetInteractionEnabled(bool enabled)
        {
            interactionEnabled = enabled;
            if (!enabled)
                ClearFocus();
        }

        private void LateUpdate()
        {
            if (!interactionEnabled || health.IsDead || interactionDistance <= 0f)
            {
                ClearFocus();
                return;
            }

            IInteractable target = null;
            Ray ray = aimCamera.ViewportPointToRay(ViewportCenter);
            if (Physics.Raycast(ray, out var hit, interactionDistance, collisionMask, QueryTriggerInteraction.Ignore)
                && registry.TryResolve(hit.collider, out var candidate) && candidate.CanInteract)
                target = candidate;

            SetFocus(target);
            if (FocusedTarget is NpcDialogue)
            {
                if (input.TalkPressedThisFrame)
                    FocusedTarget.Interact();
            }
            else if (FocusedTarget != null && input.InteractPressedThisFrame)
            {
                FocusedTarget.Interact();
            }
        }

        private void ClearFocus()
        {
            SetFocus(null);
        }

        private void SetFocus(IInteractable target)
        {
            if (ReferenceEquals(FocusedTarget, target))
                return;

            if (FocusedTarget is NpcDialogue previousNpc)
                previousNpc.SetFocused(false);

            FocusedTarget = target;

            if (FocusedTarget is NpcDialogue currentNpc)
                currentNpc.SetFocused(true);

            OnFocusChanged?.Invoke(target);
        }
    }
}
