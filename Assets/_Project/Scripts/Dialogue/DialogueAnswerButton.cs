using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Padik.Interaction
{
    public sealed class DialogueAnswerButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;

        public void Bind(string text, UnityAction onChosen)
        {
            label.text = text;
            button.onClick.AddListener(onChosen);
        }
    }
}