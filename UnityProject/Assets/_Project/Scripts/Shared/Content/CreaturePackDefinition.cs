using UnityEngine;

namespace PrimalWildHunt.Shared.Content
{
    [CreateAssetMenu(menuName = "Primal Wild Hunt/Content/Creature Pack", fileName = "CreaturePack_")]
    public sealed class CreaturePackDefinition : ScriptableObject
    {
        [SerializeField] private string packId;
        [SerializeField] private CreatureDefinition[] creatures = System.Array.Empty<CreatureDefinition>();

        public string PackId => packId;
        public CreatureDefinition[] Creatures => creatures;
    }
}
