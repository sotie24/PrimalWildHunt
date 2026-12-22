namespace PrimalWildHunt.Shared.Registry
{
    public enum ContentCategory
    {
        Creature,
        Item,
        Recipe,
        Biome,
        Building
    }

    public interface IContentDefinition
    {
        string Id { get; }
        ContentCategory Category { get; }
    }
}