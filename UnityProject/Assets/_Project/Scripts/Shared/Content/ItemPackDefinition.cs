using UnityEngine;

namespace PrimalWildHunt.Shared.Content
{
    [CreateAssetMenu(menuName = "Primal Wild Hunt/Content/Item Pack", fileName = "ItemPack_")]
    public sealed class ItemPackDefinition : ScriptableObject
    {
        [SerializeField] private string packId;
        [SerializeField] private ItemDefinition[] items = System.Array.Empty<ItemDefinition>();

        public string PackId => packId;
        public ItemDefinition[] Items => items;
    }
}
