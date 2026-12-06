using System;
using Padik.Interaction;
using UnityEngine;

namespace Padik.Inventory
{
    [DisallowMultipleComponent]
    public sealed class LootContainer : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Search Mailbox";
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private InventoryPickupFeedback feedback;

        [SerializeField, Tooltip("Items granted in order when the player searches this container.")]
        private ItemDefinition[] lootItems = Array.Empty<ItemDefinition>();

        private int nextItem;
        private bool looting;

        public string Prompt => prompt;

        public bool CanInteract =>
            isActiveAndEnabled && inventory != null &&
            !looting && nextItem < lootItems.Length;

        private void Awake() => SkipEmptyEntries();

        public void Interact()
        {
            if (!CanInteract)
                return;

            looting = true;
            try
            {
                while (nextItem < lootItems.Length)
                {
                    if (!inventory.TryAddItem(lootItems[nextItem]))
                    {
                        if (feedback != null)
                            feedback.ReportFull();

                        return;
                    }

                    nextItem++;
                    SkipEmptyEntries();
                }
            }
            finally
            {
                looting = false;
            }
        }

        private void SkipEmptyEntries()
        {
            while (nextItem < lootItems.Length && lootItems[nextItem] == null)
                nextItem++;
        }
    }
}