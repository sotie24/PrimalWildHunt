using UnityEngine;

namespace PrimalWildHunt.Shared.Content
{
    public enum CreatureBehavior
    {
        Passive,
        Neutral,
        Aggressive
    }

    [CreateAssetMenu(menuName = "Primal Wild Hunt/Content/Creature", fileName = "Creature_")]
    public sealed class CreatureDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private CreatureBehavior behavior;
        [SerializeField] private bool tameable;

        public string Id => id;
        public string DisplayName => displayName;
        public CreatureBehavior Behavior => behavior;
        public bool Tameable => tameable;
    }
}
