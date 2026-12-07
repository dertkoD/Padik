using UnityEngine;
using Padik.Combat;
using Padik.Energy;
using Padik.Interaction;

namespace Padik.Safezones
{
    [DisallowMultipleComponent]
    public sealed class SafezoneCatInteraction : MonoBehaviour, IInteractable, IDamageable
    {
        [SerializeField] private Safezone safezone;
        [SerializeField] private PlayerEnergy energy;

        private bool petted;

        public string Prompt => "Pet cat";
        
        public bool CanInteract => 
        isActiveAndEnabled && safezone != null && safezone.IsActive && safezone.Config != null
        && safezone.Config.PetEnergyRestore > 0f && energy != null && energy != null
        && !energy.IsDepleted && energy.CurrentEnergy < energy.MaxEnergy && !petted;

        public void Interact()
        {
            if (!CanInteract)
                return;
            
            petted = true;
            energy.Restore(safezone.Config.PetEnergyRestore);
        }

        public bool CanReceiveDamage => isActiveAndEnabled && safezone != null && safezone.IsActive;

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid || damage.AttackType is not (AttackType.Light or AttackType.Heavy))
                return DamageResult.Rejected;
            
            safezone.Deactivate();
            return DamageResult.Applied(0f);
        }
    }
}
