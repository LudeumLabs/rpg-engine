namespace RpgEngine.Core;

[Serializable]
public abstract class Entity(
    Guid id,
    StatBlock stats,
    List<Ability> abilities,
    List<Entity> children
)
{
    public Guid Id { get; init; } = id;
    public StatBlock Stats { get; init; } = stats;
    public List<Ability> Abilities { get; init; } = abilities;
    public List<Entity> Children { get; init; } = children;

    public override string ToString()
    {
        return $"Entity(Id: {Id}, Stats: {Stats}, Abilities: [{string.Join(", ", Abilities)}], Children: [{string.Join(", ", Children)}])";
    }
}
