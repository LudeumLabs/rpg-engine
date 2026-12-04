namespace RpgEngine.Core;

[Serializable]
public readonly struct Entity : IEquatable<Entity>
{
    public Guid Id { get; }
    public StatBlock Stats { get; }
    public (uint x, uint y, uint z) Position { get; }
    public IReadOnlyList<Ability> Abilities { get; }
    public IReadOnlyList<Entity> Children { get; }
    public IReadOnlyList<string> Tags { get; }
    public string ActorType { get; }

    public Entity(
        StatBlock stats,
        List<Ability> abilities,
        List<Entity> children,
        List<string> tags,
        string actorType = "Player",
        Guid? id = null,
        (uint x, uint y, uint z) position = default
    )
        : this(id ?? Guid.NewGuid(), stats, abilities, children, tags, position, actorType) { }

    private Entity(
        Guid id,
        StatBlock stats,
        IEnumerable<Ability> abilities,
        IEnumerable<Entity> children,
        IEnumerable<string> tags,
        (uint x, uint y, uint z) position,
        string actorType
    )
    {
        Id = id;
        Stats = stats;
        Abilities = Array.AsReadOnly(abilities.ToArray());
        Children = Array.AsReadOnly(children.ToArray());
        Tags = Array.AsReadOnly(tags.ToArray());
        Position = position;
        ActorType = actorType;
    }

    public Entity WithStats(StatBlock stats)
    {
        return new Entity(Id, stats, Abilities, Children, Tags, Position, ActorType);
    }

    public bool Equals(Entity other)
    {
        return Id == other.Id
            && Stats.Equals(other.Stats)
            && Position == other.Position
            && ActorType == other.ActorType
            && Abilities.SequenceEqual(other.Abilities)
            && Children.SequenceEqual(other.Children)
            && Tags.SequenceEqual(other.Tags);
    }

    public override bool Equals(object? obj)
    {
        return obj is Entity other && Equals(other);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Id);
        hash.Add(Stats);
        hash.Add(Position);
        hash.Add(ActorType);
        foreach (var ability in Abilities)
        {
            hash.Add(ability);
        }
        foreach (var child in Children)
        {
            hash.Add(child);
        }
        foreach (var tag in Tags)
        {
            hash.Add(tag);
        }
        return hash.ToHashCode();
    }

    public override string ToString()
    {
        return $"Entity(Id: {Id}, Stats: {Stats}, Position: {Position}, Abilities: [{string.Join(", ", Abilities)}], Children: [{string.Join(", ", Children)}], Tags: [{string.Join(", ", Tags)}])";
    }
}
