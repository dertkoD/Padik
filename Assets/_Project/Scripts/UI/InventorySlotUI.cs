using Padik.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class InventorySlotUI : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private GameObject selectedBorder;

        public void SetItem(ItemDefinition item)
        {
            icon.sprite = item != null ? item.Icon : null;
            icon.enabled = icon.sprite != null;
        }

        public void SetSelected(bool selected) => selectedBorder.SetActive(selected);
    }
}
