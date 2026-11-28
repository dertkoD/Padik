using Padik.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class InventoryUI : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private InventoryPickupFeedback feedback;
        [SerializeField] private InventorySlotUI[] slots;
        [SerializeField] private Text selectedItemName;
        [SerializeField] private GameObject inventoryNotification;

        private void OnEnable()
        {
            inventory.OnSlotChanged += SetSlot;
            inventory.OnSelectedSlotChanged += ChangeSelection;
            feedback.OnInventoryFull += ShowNotification;

            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].gameObject.SetActive(i < inventory.Capacity);
                slots[i].SetItem(inventory.GetItem(i));
                slots[i].SetSelected(i == inventory.SelectedSlotIndex);
            }
            SetName(inventory.SelectedItem);
            inventoryNotification.SetActive(false);
        }

        private void OnDisable()
        {
            inventory.OnSlotChanged -= SetSlot;
            inventory.OnSelectedSlotChanged -= ChangeSelection;
            feedback.OnInventoryFull -= ShowNotification;
        }

        private void SetSlot(int index, ItemDefinition item)
        {
            if (index < slots.Length)
                slots[index].SetItem(item);
            if (index == inventory.SelectedSlotIndex)
                SetName(item);
            if (item == null)
                inventoryNotification.SetActive(false);
        }

        private void ChangeSelection(int previous, int current)
        {
            if (previous < slots.Length)
                slots[previous].SetSelected(false);
            if (current < slots.Length)
                slots[current].SetSelected(true);
            SetName(inventory.SelectedItem);
        }

        private void SetName(ItemDefinition item)
        {
            if (item != null)
                selectedItemName.text = item.DisplayName;
            selectedItemName.gameObject.SetActive(item != null);
        }

        private void ShowNotification() => inventoryNotification.SetActive(true);
    }
}
