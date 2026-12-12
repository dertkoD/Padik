using Padik.Health;
using UnityEngine;

namespace Padik.Inventory
{
    public readonly struct ItemUseContext
    {
        public PlayerHealth Health { get; }

        public ItemUseContext(PlayerHealth health)
        {
            Health = health;
        }
    }

    public abstract class ItemUseEffect : ScriptableObject
    {
        public abstract bool TryApply(in ItemUseContext context);
    }
}
