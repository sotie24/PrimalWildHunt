using UnityEngine;

namespace PrimalWildHunt.Shared.Content
{
    public enum ItemCategory
    {
        Resource,
        Tool,
        Consumable,
        Structure
    }

    [CreateAssetMenu(menuName = "Primal Wild Hunt/Content/Item", fileName = "Item_")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private ItemCategory category;
        [SerializeField] [Min(1)] private int maxStack = 1;

        public string Id => id;
        public string DisplayName => displayName;
        public ItemCategory Category => category;
        public int MaxStack => maxStack;
    }
}
