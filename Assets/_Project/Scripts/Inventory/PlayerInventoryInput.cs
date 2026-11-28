using Padik.Energy;
using Padik.Player;
using UnityEngine;

namespace Padik.Inventory
{
    [DisallowMultipleComponent]
    public sealed class PlayerInventoryInput : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private PlayerItemUser itemUser;
        [SerializeField] private PlayerEnergy energy;

        private bool inventoryInputEnabled = true;
        private bool CanHandleInput => inventoryInputEnabled && !energy.IsDepleted;

        public void SetInventoryInputEnabled(bool enabled) => inventoryInputEnabled = enabled;

        private void OnEnable()
        {
            input.OnInventorySlotPressed += SelectSlot;
            input.OnUseItemPressed += UseItem;
        }

        private void OnDisable()
        {
            input.OnInventorySlotPressed -= SelectSlot;
            input.OnUseItemPressed -= UseItem;
        }

        private void SelectSlot(int index)
        {
            if (CanHandleInput)
                inventory.SelectSlot(index);
        }

        private void UseItem()
        {
            if (CanHandleInput)
                itemUser.TryUseSelectedItem();
        }
    }
}
