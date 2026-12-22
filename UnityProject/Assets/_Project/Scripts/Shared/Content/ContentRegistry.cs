using System;
using System.Collections.Generic;

namespace PrimalWildHunt.Shared.Registry
{
    public sealed class ContentRegistry
    {
        private readonly Dictionary<string, IContentDefinition> _byId =
            new Dictionary<string, IContentDefinition>(StringComparer.Ordinal);

        public int Count => _byId.Count;

        public void Clear() => _byId.Clear();

        public bool RegisterPack(ContentPack pack, out List<string> errors)
        {
            errors = new List<string>();
            if (pack == null)
            {
                errors.Add("ContentPack reference is null.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(pack.PackId))
            {
                errors.Add($"ContentPack '{pack.name}' is missing a valid PackId.");
                return false;
            }

            foreach (IContentDefinition def in pack.AllDefinitions())
            {
                if (def == null || string.IsNullOrWhiteSpace(def.Id))
                {
                    errors.Add($"Pack '{pack.PackId}' contains an entry with an empty Id.");
                    continue;
                }

                if (_byId.ContainsKey(def.Id))
                {
                    errors.Add($"Duplicate content Id '{def.Id}' in pack '{pack.PackId}'.");
                    continue;
                }

                _byId[def.Id] = def;
            }

            return errors.Count == 0;
        }

        public bool TryGet<T>(string id, out T definition) where T : class, IContentDefinition
        {
            definition = null;
            if (string.IsNullOrWhiteSpace(id))
                return false;

            if (_byId.TryGetValue(id, out IContentDefinition raw) && raw is T typed)
            {
                definition = typed;
                return true;
            }

            return false;
        }
    }
}