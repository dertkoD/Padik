using Padik.Energy;
using UnityEngine;

namespace Padik.Inventory
{
    [DisallowMultipleComponent]
    public sealed class PlayerItemUser : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private ItemDefinition beerItem;
        [SerializeField] private PlayerBottleThrower bottleThrower;

        private bool usageEnabled = true;
        private bool useInProgress;

        public void SetItemUsageEnabled(bool enabled) => usageEnabled = enabled;

        public bool TryUseSelectedItem()
        {
            if (!isActiveAndEnabled || !usageEnabled || useInProgress || energy.IsDepleted)
                return false;

            int index = inventory.SelectedSlotIndex;
            var item = inventory.GetItem(index);
            if (item == null)
                return false;

            uint version = inventory.GetSlotVersion(index);
            useInProgress = true;
            try
            {
                bool used = item == beerItem
                    ? bottleThrower != null && bottleThrower.TryEquip()
                    : item.UseEffect != null && item.UseEffect.TryApply(new ItemUseContext(energy));

                if (!used)
                    return false;

                // An effect can raise events. Never remove a replacement added by a listener.
                inventory.RemoveUsedItem(index, version);
                return true;
            }
            finally
            {
                useInProgress = false;
            }
        }
    }
}
