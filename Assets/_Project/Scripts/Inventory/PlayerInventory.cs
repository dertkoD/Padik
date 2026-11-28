using System;
using UnityEngine;

namespace Padik.Inventory
{
    [DisallowMultipleComponent]
    public sealed class PlayerInventory : MonoBehaviour
    {
        private struct Slot
        {
            public ItemDefinition Item;
            public uint Version;
        }

        [SerializeField, Min(1)] private int capacity = 8;

        private Slot[] slots;
        private Slot[] Slots => slots ??= new Slot[Mathf.Max(1, capacity)];

        public int Capacity => Slots.Length;
        public int SelectedSlotIndex { get; private set; }
        public ItemDefinition SelectedItem => GetItem(SelectedSlotIndex);
        public bool HasFreeSlot => FirstFreeSlot() >= 0;

        public event Action<int, ItemDefinition> OnSlotChanged;
        public event Action<int, int> OnSelectedSlotChanged;

        private void Awake()
        {
            slots ??= new Slot[Mathf.Max(1, capacity)];
        }

        public ItemDefinition GetItem(int index)
        {
            return IsValidIndex(index) ? Slots[index].Item : null;
        }

        public bool TryAddItem(ItemDefinition item)
        {
            if (item == null)
                return false;

            int index = FirstFreeSlot();
            if (index < 0)
                return false;

            SetItem(index, item);
            return true;
        }

        public bool TryRemoveItem(int index)
        {
            if (GetItem(index) == null)
                return false;

            SetItem(index, null);
            return true;
        }

        public bool SelectSlot(int index)
        {
            if (!IsValidIndex(index))
                return false;

            if (SelectedSlotIndex != index)
            {
                int previous = SelectedSlotIndex;
                SelectedSlotIndex = index;
                OnSelectedSlotChanged?.Invoke(previous, index);
            }
            return true;
        }

        public void ClearInventory()
        {
            for (int i = 0; i < Capacity; i++)
                TryRemoveItem(i);
        }

        internal uint GetSlotVersion(int index) => Slots[index].Version;

        internal void RemoveUsedItem(int index, uint version)
        {
            if (Slots[index].Version == version)
                TryRemoveItem(index);
        }

        private bool IsValidIndex(int index) => (uint)index < (uint)Capacity;

        private int FirstFreeSlot()
        {
            var storage = Slots;
            for (int i = 0; i < storage.Length; i++)
                if (storage[i].Item == null)
                    return i;
            return -1;
        }

        private void SetItem(int index, ItemDefinition item)
        {
            ref Slot slot = ref Slots[index];
            slot.Item = item;
            slot.Version++;
            OnSlotChanged?.Invoke(index, item);
        }
    }
}
