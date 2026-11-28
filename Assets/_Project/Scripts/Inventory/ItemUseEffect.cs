using Padik.Energy;
using UnityEngine;

namespace Padik.Inventory
{
    public readonly struct ItemUseContext
    {
        public PlayerEnergy Energy { get; }

        public ItemUseContext(PlayerEnergy energy)
        {
            Energy = energy;
        }
    }

    public abstract class ItemUseEffect : ScriptableObject
    {
        public abstract bool TryApply(in ItemUseContext context);
    }
}
