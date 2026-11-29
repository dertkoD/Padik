using UnityEngine;
using Padik.Combat;

namespace Padik.Interaction
{
    public sealed class NpcDialogue : MonoBehaviour, IInteractable
    {
        [SerializeField] private DialogueDefinition dialogue;
        [SerializeField] private DialoguePanel panel;
        [SerializeField] private GameObject talkPrompt;
        [SerializeField] private EnemyHealth health;

        public string Prompt => "[F] Talk";

        public bool CanInteract =>
            isActiveAndEnabled
            && (health == null || !health.IsDefeated)
            && dialogue != null
            && panel != null
            && !panel.IsOpen;

        public void SetFocused(bool focused)
        {
            if (talkPrompt != null)
                talkPrompt.SetActive(focused && CanInteract);
        }

        public void Interact()
        {
            if (!CanInteract)
                return;

            panel.Open(dialogue);
            SetFocused(false);
        }
        
        private void Awake() => SetFocused(false);
        
        private void OnDisable() => SetFocused(false);
    }
}
