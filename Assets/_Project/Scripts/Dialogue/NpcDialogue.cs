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
        [SerializeField] private EnemyTarget enemyTarget;
        [SerializeField, Tooltip("Optional speaker name shown instead of the name in the dialogue asset.")]
        private string speakerName;

        private bool wasAutonomous;
        private bool participating;

        public string Prompt => "[F] Talk";
        public bool HasWorldPrompt => talkPrompt != null;

        public bool CanInteract =>
            isActiveAndEnabled
            && (health == null || !health.IsDefeated)
            && (enemy == null || (enemyTarget != null && !enemy.IsHostile))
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

            if (!panel.Open(dialogue, speakerName, enemy != null ? StartCombat : null))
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

        private void StartCombat() => enemy.SetHostile(enemyTarget);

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
