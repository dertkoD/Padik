using UnityEngine;

namespace Padik.Inventory
{
    [CreateAssetMenu(menuName = "Padik/Items/Restore Energy Effect")]
    public sealed class RestoreEnergyEffect : ItemUseEffect
    {
        [SerializeField, Min(0f)] private float amount = 5f;

        public override bool TryApply(in ItemUseContext context)
        {
            var energy = context.Energy;
            if (energy == null || energy.IsDepleted || energy.CurrentEnergy >= energy.MaxEnergy)
                return false;

            float before = energy.CurrentEnergy;
            energy.Restore(amount);
            return energy.CurrentEnergy > before;
        }
    }
}
