using UnityEngine;

namespace Padik.Interaction
{
    [DisallowMultipleComponent]
    public sealed class MailboxInteractionProbe : MonoBehaviour, IInteractable
    {
        public string Prompt => "Search Mailbox";
        public int InteractionCount { get; private set; }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public bool CanInteract => isActiveAndEnabled;
#else
        public bool CanInteract => false;
#endif

        public void Interact()
        {
            if (CanInteract)
                InteractionCount++;
        }
    }
}
