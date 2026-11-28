using Padik.Interaction;
using UnityEngine;

namespace Padik.Inventory
{
    [DisallowMultipleComponent]
    public sealed class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemDefinition item;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private InventoryPickupFeedback feedback;

        private bool pickupInProgress;
        private bool pickedUp;

        public string Prompt { get; private set; }
        public bool CanInteract => isActiveAndEnabled && item != null && inventory != null
            && !pickupInProgress && !pickedUp;

        private void Awake()
        {
            if (item != null)
                Prompt = "Pick up " + item.DisplayName;
        }

        public void Interact()
        {
            if (!CanInteract)
                return;

            pickupInProgress = true;
            try
            {
                if (!inventory.TryAddItem(item))
                {
                    if (feedback != null)
                        feedback.ReportFull();
                    return;
                }

                pickedUp = true;
                gameObject.SetActive(false);
            }
            finally
            {
                pickupInProgress = false;
            }
        }
    }
}
