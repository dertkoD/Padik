using UnityEngine;
using Padik.Combat;
    
namespace Padik.Interaction    
{
    [DisallowMultipleComponent]
    public sealed  class ApartmentDoor : MonoBehaviour, IDamageable
    {
        [SerializeField] private DialogueDefinition residentDialogue;
        [SerializeField] private DialoguePanel dialoguePanel;
        [SerializeField] private AudioSource knockSource;
        [SerializeField] private AudioClip knockClip;

        public bool CanReceiveDamage => isActiveAndEnabled;

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid)
                return DamageResult.Rejected;

            switch (damage.AttackType)
            {
                case AttackType.Light:
                    Knock();
                    return DamageResult.Applied(0f);
                
                case AttackType.Heavy:
                    OpenDoor();
                    return DamageResult.Applied(0f);
                
                default:
                    return DamageResult.Rejected;
            }
        }

        private void Knock()
        {
            if (knockSource != null && knockClip != null)
                knockSource.PlayOneShot(knockClip);

            if (dialoguePanel != null && residentDialogue != null &&
                !dialoguePanel.IsOpen && !IsInvoking(nameof(ReplyToKnock)))
            {
                Invoke(nameof(ReplyToKnock), 1f);
            }
        }

        private void ReplyToKnock()
        {
            if (dialoguePanel != null && residentDialogue != null)
                dialoguePanel.Open(residentDialogue, openDoorSelected: OpenDoor);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(ReplyToKnock));
        }

        private void OpenDoor()
        {
            gameObject.SetActive(false);
        }
    }
}
