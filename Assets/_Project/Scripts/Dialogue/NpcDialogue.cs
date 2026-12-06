using UnityEngine;
using Padik.Combat;
using Padik.Enemies;

namespace Padik.Interaction
{
    public sealed class NpcDialogue : MonoBehaviour, IInteractable
    {
        [SerializeField] private DialogueDefinition dialogue;
        [SerializeField] private DialoguePanel panel;
        [SerializeField] private GameObject talkPrompt;
        [SerializeField] private EnemyHealth health;
        [SerializeField] private EnemyStateMachine enemy;

        private bool wasAutonomous;
        private bool participating;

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
            if (!panel.IsOpen)
                return;

            if (enemy != null)
            {
                participating = true;
                wasAutonomous = enemy.IsAutonomousCombatEnabled;
                enemy.SetAutonomousCombatEnabled(false);
                panel.OnClosed += RestoreAutonomy;
            }
            SetFocused(false);
        }

        private void Awake()
        {
            if (enemy != null)
                enemy.SetAutomaticAggression(false);
            SetFocused(false);
        }

        private void OnDisable()
        {
            SetFocused(false);
            if (participating)
                RestoreAutonomy();
        }

        private void RestoreAutonomy()
        {
            participating = false;
            if (panel != null)
                panel.OnClosed -= RestoreAutonomy;
            if (enemy != null)
                enemy.SetAutonomousCombatEnabled(wasAutonomous);
        }
    }
}
