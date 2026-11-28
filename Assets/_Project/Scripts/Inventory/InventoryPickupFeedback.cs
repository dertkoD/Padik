using System;
using UnityEngine;

namespace Padik.Inventory
{
    [DisallowMultipleComponent]
    public sealed class InventoryPickupFeedback : MonoBehaviour
    {
        public event Action OnInventoryFull;

        internal void ReportFull() => OnInventoryFull?.Invoke();
    }
}
