using System.Collections.Generic;
using UnityEngine;

namespace PrimalWildHunt.Shared.Registry
{
    [CreateAssetMenu(menuName = "Primal Wild Hunt/Content Pack", fileName = "ContentPack_BaseGame")]
    public sealed class ContentPack : ScriptableObject
    {
        [SerializeField] private string packId = "pack.base_game";
        [SerializeField] private int schemaVersion = 1;
        [SerializeField] private List<CreatureDefinitionDto> creatures = new List<CreatureDefinitionDto>();
        [SerializeField] private List<ItemDefinitionDto> items = new List<ItemDefinitionDto>();

        public string PackId => packId;
        public int SchemaVersion => schemaVersion;
        public IReadOnlyList<CreatureDefinitionDto> Creatures => creatures;
        public IReadOnlyList<ItemDefinitionDto> Items => items;

        public IEnumerable<IContentDefinition> AllDefinitions()
        {
            for (int i = 0; i < creatures.Count; i++)
                yield return creatures[i];

            for (int i = 0; i < items.Count; i++)
                yield return items[i];
        }
    }

    [System.Serializable]
    public sealed class CreatureDefinitionDto : IContentDefinition
    {
        public string id;
        public string displayName;
        public bool isTameable;
        public bool isAggressive;
        public float baseHealth = 100f;

        public string Id => id;
        public ContentCategory Category => ContentCategory.Creature;
    }

    [System.Serializable]
    public sealed class ItemDefinitionDto : IContentDefinition
    {
        public string id;
        public string displayName;
        public int maxStack = 99;

        public string Id => id;
        public ContentCategory Category => ContentCategory.Item;
    }
}