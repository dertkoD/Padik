using Padik.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class InteractionPromptUI : MonoBehaviour
    {
        [SerializeField] private PlayerInteraction interaction;
        [SerializeField] private GameObject promptPanel;
        [SerializeField] private Text promptLabel;

        private void OnEnable()
        {
            interaction.OnFocusChanged += ShowPrompt;
            ShowPrompt(interaction.FocusedTarget);
        }

        private void OnDisable()
        {
            interaction.OnFocusChanged -= ShowPrompt;
            promptPanel.SetActive(false);
        }

        private void ShowPrompt(IInteractable target)
        {
            if (target is NpcDialogue)
                target = null;

            if (target != null)
                promptLabel.text = "[E] " + target.Prompt;
            promptPanel.SetActive(target != null);
        }
    }
}
