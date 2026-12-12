using UnityEngine;
using Padik.Combat;
    
namespace Padik.Interaction    
{
    [DisallowMultipleComponent]
    public sealed  class ApartmentDoor : MonoBehaviour, IDamageable
    {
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
                case AttackType.Kick:
                    gameObject.SetActive(false);
                    return DamageResult.Applied(0f);
                
                default:
                    return DamageResult.Rejected;
            }
        }

        private void Knock()
        {
            if (knockSource != null && knockClip != null)
                knockSource.PlayOneShot(knockClip);
        }
    }
}
