using System;
using System.Collections.Generic;
using UnityEngine;

namespace PrimalWildHunt.Shared.Content
{
    [CreateAssetMenu(menuName = "Primal Wild Hunt/Content/Registry", fileName = "ContentRegistry")]
    public sealed class ContentRegistry : ScriptableObject
    {
        [SerializeField] private CreaturePackDefinition[] creaturePacks = Array.Empty<CreaturePackDefinition>();
        [SerializeField] private ItemPackDefinition[] itemPacks = Array.Empty<ItemPackDefinition>();

        private readonly Dictionary<string, CreatureDefinition> creaturesById =
            new Dictionary<string, CreatureDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, ItemDefinition> itemsById =
            new Dictionary<string, ItemDefinition>(StringComparer.Ordinal);

        public IReadOnlyList<CreaturePackDefinition> CreaturePacks => creaturePacks;
        public IReadOnlyList<ItemPackDefinition> ItemPacks => itemPacks;

        private void OnEnable()
        {
            RebuildIndexes();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            RebuildIndexes();
        }
#endif

        public void RebuildIndexes()
        {
            creaturesById.Clear();
            itemsById.Clear();

            foreach (CreaturePackDefinition pack in creaturePacks)
            {
                if (pack == null)
                {
                    Debug.LogError($"[{name}] Creature pack entry is null.", this);
                    continue;
                }

                if (!IsValidId(pack.PackId))
                {
                    Debug.LogError($"[{name}] Creature pack '{pack.name}' has an invalid pack ID.", this);
                }

                foreach (CreatureDefinition creature in pack.Creatures)
                {
                    if (!TryIndex(creaturesById, pack, creature, creature == null ? null : creature.Id))
                    {
                        continue;
                    }
                }
            }

            foreach (ItemPackDefinition pack in itemPacks)
            {
                if (pack == null)
                {
                    Debug.LogError($"[{name}] Item pack entry is null.", this);
                    continue;
                }

                if (!IsValidId(pack.PackId))
                {
                    Debug.LogError($"[{name}] Item pack '{pack.name}' has an invalid pack ID.", this);
                }

                foreach (ItemDefinition item in pack.Items)
                {
                    if (!TryIndex(itemsById, pack, item, item == null ? null : item.Id))
                    {
                        continue;
                    }
                }
            }
        }

        public bool TryGetCreature(string id, out CreatureDefinition creature)
        {
            return creaturesById.TryGetValue(id ?? string.Empty, out creature);
        }

        public bool TryGetItem(string id, out ItemDefinition item)
        {
            return itemsById.TryGetValue(id ?? string.Empty, out item);
        }

        private static bool TryIndex<T>(Dictionary<string, T> index, ScriptableObject pack,
            T definition, string id) where T : ScriptableObject
        {
            if (definition == null)
            {
                Debug.LogError($"[{pack.name}] Contains a null definition.", pack);
                return false;
            }

            if (!IsValidId(id))
            {
                Debug.LogError($"[{pack.name}] '{definition.name}' has an invalid ID.", pack);
                return false;
            }

            if (index.ContainsKey(id))
            {
                Debug.LogError($"Duplicate content ID '{id}' in pack '{pack.name}'.", pack);
                return false;
            }

            index.Add(id, definition);
            return true;
        }

        private static bool IsValidId(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && id == id.Trim();
        }
    }
}
