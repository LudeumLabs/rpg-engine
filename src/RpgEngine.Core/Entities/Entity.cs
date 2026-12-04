namespace RpgEngine.Core;

[Serializable]
public struct Entity(
    StatBlock stats,
    List<Ability> abilities,
    List<Entity> children,
    List<string> tags
)
{
    public readonly Guid Id { get; init; } = Guid.NewGuid();
    public StatBlock Stats { get; init; } = stats;
    public (uint x, uint y, uint z) Position { get; init; } = (0, 0, 0);
    public List<Ability> Abilities { get; init; } = abilities;
    public List<Entity> Children { get; init; } = children;
    public List<string> Tags { get; init; } = tags;
    public string ActorType { get; init; } = "Player";

    public override string ToString()
    {
        return $"Entity(Id: {Id}, Stats: {Stats}, Position: {Position}, Abilities: [{string.Join(", ", Abilities)}], Children: [{string.Join(", ", Children)}], Tags: [{string.Join(", ", Tags)}])";
    }
}
