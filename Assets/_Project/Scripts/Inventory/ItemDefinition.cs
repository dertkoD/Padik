using UnityEngine;

namespace Padik.Inventory
{
    [CreateAssetMenu(menuName = "Padik/Items/Item Definition")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private ItemUseEffect useEffect;

        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public ItemUseEffect UseEffect => useEffect;
    }
}
